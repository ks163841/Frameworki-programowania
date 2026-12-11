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
		public string SerialNumber { get; set; } = string.Empty;

		public string Category { get; set; } = string.Empty; 

		public DateTime PurchaseDate { get; set; }

		public List<Loan> Loans { get; set; } = new();
	}
}
