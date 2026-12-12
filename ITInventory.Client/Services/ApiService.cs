using System.Net.Http.Json;
using ITInventory.Client.Models;

namespace ITInventory.Client.Services;

public class ApiException(string message) : Exception(message);

public class ApiService(HttpClient http)
{
	private record ErrorBody(string? Message);

	public Task<List<Equipment>> GetEquipmentsAsync() => GetAsync<List<Equipment>>("api/equipment");
	public Task<Equipment> GetEquipmentAsync(int id) => GetAsync<Equipment>($"api/equipment/{id}");
	public Task<Equipment> CreateEquipmentAsync(Equipment e) => PostAsync("api/equipment", e);
	public Task UpdateEquipmentAsync(Equipment e) => SendAsync(() => http.PutAsJsonAsync($"api/equipment/{e.Id}", e));
	public Task DeleteEquipmentAsync(int id) => SendAsync(() => http.DeleteAsync($"api/equipment/{id}"));

	public Task<List<Loan>> GetLoansAsync() => GetAsync<List<Loan>>("api/loans");
	public Task<Loan> CreateLoanAsync(Loan l) => PostAsync("api/loans", l);
	public Task UpdateLoanAsync(Loan l) => SendAsync(() => http.PutAsJsonAsync($"api/loans/{l.Id}", l));
	public Task DeleteLoanAsync(int id) => SendAsync(() => http.DeleteAsync($"api/loans/{id}"));

	private async Task<T> GetAsync<T>(string url)
	{
		var response = await SendAsync(() => http.GetAsync(url));
		return (await response.Content.ReadFromJsonAsync<T>())!;
	}

	private async Task<T> PostAsync<T>(string url, T body)
	{
		var response = await SendAsync(() => http.PostAsJsonAsync(url, body));
		return (await response.Content.ReadFromJsonAsync<T>())!;
	}

	private static async Task<HttpResponseMessage> SendAsync(Func<Task<HttpResponseMessage>> call)
	{
		HttpResponseMessage response;
		try
		{
			response = await call();
		}
		catch (HttpRequestException)
		{
			throw new ApiException("Nie można połączyć się z serwerem API. Sprawdź, czy jest uruchomiony.");
		}

		if (!response.IsSuccessStatusCode)
		{
			string? msg = null;
			try { msg = (await response.Content.ReadFromJsonAsync<ErrorBody>())?.Message; } catch { }
			throw new ApiException(msg ?? $"Serwer zwrócił błąd {(int)response.StatusCode}.");
		}
		return response;
	}
}
