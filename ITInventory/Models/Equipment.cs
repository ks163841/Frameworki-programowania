using System.ComponentModel.DataAnnotations;
namespace ITInventory.Models
{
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

		[PastOrToday(ErrorMessage = "Data zakupu jest nieprawidłowa lub z przyszłości.")]
		public DateTime PurchaseDate { get; set; }

		public List<Loan> Loans { get; set; } = new();
	}
}
