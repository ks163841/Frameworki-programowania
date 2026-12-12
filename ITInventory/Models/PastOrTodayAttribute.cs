using System.ComponentModel.DataAnnotations;

namespace ITInventory.Models
{
	public class PastOrTodayAttribute : ValidationAttribute
	{
		public override bool IsValid(object? value) =>
			value is not DateTime d || (d.Date <= DateTime.Today && d.Year >= 1990);
	}
}