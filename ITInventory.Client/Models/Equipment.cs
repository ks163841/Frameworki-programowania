using System.ComponentModel.DataAnnotations;

namespace ITInventory.Client.Models;

public class Equipment
{
	public int Id { get; set; }

	[Required(ErrorMessage = "Nazwa sprzętu jest wymagana.")]
	[StringLength(100, ErrorMessage = "Nazwa może mieć maksymalnie 100 znaków.")]
	public string Name { get; set; } = string.Empty;

	[Required(ErrorMessage = "Numer seryjny jest wymagany.")]
	[StringLength(50, ErrorMessage = "Numer seryjny może mieć maksymalnie 50 znaków.")]
	public string SerialNumber { get; set; } = string.Empty;

	[Required(ErrorMessage = "Kategoria jest wymagana.")]
	[StringLength(50, ErrorMessage = "Kategoria może mieć maksymalnie 50 znaków.")]
	public string Category { get; set; } = string.Empty;

	[Required(ErrorMessage = "Data zakupu jest wymagana.")]
	[PastOrToday(ErrorMessage = "Data zakupu nie może być z przyszłości.")]
	public DateTime? PurchaseDate { get; set; } = DateTime.Today;
}

public class PastOrTodayAttribute : ValidationAttribute
{
	public override bool IsValid(object? value) => value is not DateTime d || d.Date <= DateTime.Today;
}
