using System.ComponentModel.DataAnnotations;

namespace ITInventory.Client.Models;

public class Loan
{
	public int Id { get; set; }

	[Required(ErrorMessage = "Imię i nazwisko jest wymagane.")]
	[StringLength(100, MinimumLength = 3, ErrorMessage = "Imię i nazwisko musi mieć od 3 do 100 znaków.")]
	public string BorrowerName { get; set; } = string.Empty;

	public DateTime BorrowDate { get; set; } = DateTime.Now;

	public DateTime? ReturnDate { get; set; }

	public bool IsReturned { get; set; }

	[Range(1, int.MaxValue, ErrorMessage = "Wybierz sprzęt.")]
	public int EquipmentId { get; set; }
}
