using System.Text.Json;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace ITInventory.Tests;

[TestFixture]
public class EquipmentTests : PageTest
{
	private static readonly string BaseUrl =
		(Environment.GetEnvironmentVariable("BASE_URL") ?? "http://localhost:5080").TrimEnd('/');

	private static string Unique(string prefix) => $"{prefix}-{Guid.NewGuid():N}"[..20];

	private async Task AddAsync(string name, string serial, string category = "Laptopy", string date = "2024-01-15")
	{
		await Page.GotoAsync($"{BaseUrl}/sprzet/nowy");
		await Page.Locator("#name").FillAsync(name);
		await Page.Locator("#serial").FillAsync(serial);
		await Page.Locator("#category").FillAsync(category);
		await Page.Locator("#date").FillAsync(date);
		await Page.GetByRole(AriaRole.Button, new() { Name = "Zapisz" }).ClickAsync();
	}

	private async Task AddAndOpenListAsync(string name)
	{
		await AddAsync(name, Unique("SN"));
		await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = name })).ToBeVisibleAsync();
		await Page.GotoAsync($"{BaseUrl}/sprzet");
	}

	private ILocator Card(string name) => Page.Locator(".card", new() { HasText = name });

	[Test]
	public async Task Home_ShowsNavigation()
	{
		await Page.GotoAsync(BaseUrl);
		await Expect(Page.Locator("nav")).ToBeVisibleAsync();
		await Page.Locator("nav").GetByRole(AriaRole.Link, new() { Name = "Wypożyczenia" }).ClickAsync();
		await Expect(Page).ToHaveURLAsync($"{BaseUrl}/wypozyczenia");
	}

	[Test]
	public async Task AddEquipment_AppearsOnList()
	{
		var name = Unique("Add");
		await AddAndOpenListAsync(name);
		await Expect(Card(name)).ToBeVisibleAsync();
	}

	[Test]
	public async Task EditEquipment_ChangesName()
	{
		var name = Unique("Edit");
		var newName = Unique("Edited");
		await AddAndOpenListAsync(name);
		await Card(name).GetByRole(AriaRole.Link, new() { Name = "Edytuj" }).ClickAsync();
		await Page.Locator("#name").FillAsync(newName);
		await Page.GetByRole(AriaRole.Button, new() { Name = "Zapisz" }).ClickAsync();
		await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = newName })).ToBeVisibleAsync();
		await Page.GotoAsync($"{BaseUrl}/sprzet");
		await Expect(Card(newName)).ToBeVisibleAsync();
		await Expect(Card(name)).ToHaveCountAsync(0);
	}

	[Test]
	public async Task DeleteEquipment_RemovesFromList()
	{
		var name = Unique("Del");
		await AddAndOpenListAsync(name);
		await Card(name).GetByRole(AriaRole.Link, new() { Name = "Szczegóły" }).ClickAsync();
		await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = name })).ToBeVisibleAsync();
		await Page.GetByRole(AriaRole.Button, new() { Name = "Usuń" }).ClickAsync();
		await Expect(Page).ToHaveURLAsync($"{BaseUrl}/sprzet");
		await Expect(Card(name)).ToHaveCountAsync(0);
	}

	[Test]
	public async Task AddEquipment_EmptyForm_ShowsValidationAndDoesNotSave()
	{
		await Page.GotoAsync($"{BaseUrl}/sprzet/nowy");
		await Page.GetByRole(AriaRole.Button, new() { Name = "Zapisz" }).ClickAsync();
		await Expect(Page.Locator(".validation-message").First).ToBeVisibleAsync();
		await Expect(Page).ToHaveURLAsync($"{BaseUrl}/sprzet/nowy");
	}

	[Test]
	public async Task AddEquipment_FutureDate_IsRejected()
	{
		await AddAsync(Unique("Future"), Unique("SN"), date: "2999-01-01");
		await Expect(Page.Locator(".validation-message").First).ToBeVisibleAsync();
		await Expect(Page).ToHaveURLAsync($"{BaseUrl}/sprzet/nowy");
	}

	[Test]
	public async Task Details_UnknownId_ShowsError()
	{
		await Page.GotoAsync($"{BaseUrl}/sprzet/99999999");
		await Expect(Page.Locator(".alert-danger")).ToBeVisibleAsync();
	}

	[Test]
	public async Task Api_InvalidData_IsRejectedByServer()
	{
		var body = JsonSerializer.Serialize(new { name = "", serialNumber = "", category = "", purchaseDate = "2999-01-01T00:00:00" });
		var response = await Page.APIRequest.PostAsync($"{BaseUrl}/api/equipment", new()
		{
			Headers = new Dictionary<string, string> { ["Content-Type"] = "application/json" },
			Data = body
		});
		Assert.That(response.Status, Is.EqualTo(400));
	}
}