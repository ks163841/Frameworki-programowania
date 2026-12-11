using ITInventory.Data;
using ITInventory.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITInventory.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class LoansController : ControllerBase
	{
		private readonly AppDbContext _context;

		public LoansController(AppDbContext context)
		{
			_context = context;
		}

		// GET: api/loans
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Loan>>> GetLoans()
		{
			return await _context.Loans.Include(l => l.Equipment).ToListAsync();
		}

		// GET: api/loans/{id}
		[HttpGet("{id}")]
		public async Task<ActionResult<Loan>> GetLoan(int id)
		{
			var loan = await _context.Loans
				.Include(l => l.Equipment)
				.FirstOrDefaultAsync(l => l.Id == id);

			if (loan == null)
			{
				return NotFound(new { message = "Nie znaleziono wypożyczenia o podanym ID." });
			}

			return loan;
		}

		// POST: api/loans (Rejestracja nowego wypożyczenia)
		[HttpPost]
		public async Task<ActionResult<Loan>> PostLoan(Loan loan)
		{
			// Sprawdzamy, czy sprzęt, który chcemy wypożyczyć, w ogóle istnieje
			var equipmentExists = await _context.Equipments.AnyAsync(e => e.Id == loan.EquipmentId);
			if (!equipmentExists)
			{
				return BadRequest(new { message = "Podany sprzęt nie istnieje." });
			}

			_context.Loans.Add(loan);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetLoan), new { id = loan.Id }, loan);
		}

		// PUT: api/loans/5 (Aktualizacja / Zwrot sprzętu)
		[HttpPut("{id}")]
		public async Task<IActionResult> PutLoan(int id, Loan loan)
		{
			if (id != loan.Id)
			{
				return BadRequest(new { message = "ID w adresie URL nie zgadza się z ID wypożyczenia." });
			}

			_context.Entry(loan).State = EntityState.Modified;

			try
			{
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!_context.Loans.Any(l => l.Id == id))
				{
					return NotFound(new { message = "Nie znaleziono wypożyczenia o podanym ID." });
				}
				else
				{
					throw;
				}
			}

			return NoContent();
		}

		// DELETE: api/loans/5
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteLoan(int id)
		{
			var loan = await _context.Loans.FindAsync(id);
			if (loan == null)
			{
				return NotFound(new { message = "Nie znaleziono wypożyczenia o podanym ID." });
			}

			_context.Loans.Remove(loan);
			await _context.SaveChangesAsync();

			return NoContent();
		}
	}
}