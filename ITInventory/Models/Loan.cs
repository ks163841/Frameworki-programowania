using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ITInventory.Models
{
	public class Loan
	{
		public int Id { get; set; }

		[Required(ErrorMessage = "Imię i nazwisko użytkownika jest wymagane.")]
		[StringLength(100, MinimumLength = 3, ErrorMessage = "Imię i nazwisko musi mieć od 3 do 100 znaków.")]
		public string BorrowerName { get; set; } = string.Empty; 

		public DateTime BorrowDate { get; set; } = DateTime.Now;  

		public DateTime? ReturnDate { get; set; }                  

		public bool IsReturned { get; set; } = false;             

		[Range(1, int.MaxValue, ErrorMessage = "Identyfikator sprzętu jest wymagany.")]
		public int EquipmentId { get; set; }

		[JsonIgnore]
		public Equipment? Equipment { get; set; }
	}
}