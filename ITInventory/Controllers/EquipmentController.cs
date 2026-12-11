using ITInventory.Data;
using ITInventory.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITInventory.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class EquipmentController : ControllerBase
	{
		private readonly AppDbContext _context;

		public EquipmentController(AppDbContext context)
		{
			_context = context;
		}

		// GET: api/equipment (Pobieranie listy całego sprzętu)
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Equipment>>> GetEquipments()
		{
			return await _context.Equipments.ToListAsync();
		}

		// GET: api/equipment/{id} (Pobieranie jednego elementu po ID)
		[HttpGet("{id}")]
		public async Task<ActionResult<Equipment>> GetEquipment(int id)
		{
			var equipment = await _context.Equipments.FindAsync(id);

			if (equipment == null)
			{
				return NotFound(new { message = "Nie znaleziono sprzętu o podanym ID." });
			}

			return equipment;
		}

		// POST: api/equipment (Dodawanie nowego sprzętu)
		[HttpPost]
		public async Task<ActionResult<Equipment>> PostEquipment(Equipment equipment)
		{


			_context.Equipments.Add(equipment);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetEquipment), new { id = equipment.Id }, equipment);
		}

		// PUT: api/equipment/{id} (Edycja istniejącego sprzętu)
		[HttpPut("{id}")]
		public async Task<IActionResult> PutEquipment(int id, Equipment equipment)
		{
			if (id != equipment.Id)
			{
				return BadRequest(new { message = "ID w adresie URL nie zgadza się z ID obiektu." });
			}

			_context.Entry(equipment).State = EntityState.Modified;

			try
			{
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!EquipmentExists(id))
				{
					return NotFound(new { message = "Nie znaleziono sprzętu o podanym ID." });
				}
				else
				{
					throw;
				}
			}

			return NoContent(); // Status 204 - operacja udana, brak treści do zwrotu
		}

		// DELETE: api/equipment/{id}(Usuwanie sprzętu)
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteEquipment(int id)
		{
			var equipment = await _context.Equipments.FindAsync(id);
			if (equipment == null)
			{
				return NotFound(new { message = "Nie znaleziono sprzętu o podanym ID." });
			}

			_context.Equipments.Remove(equipment);
			await _context.SaveChangesAsync();

			return NoContent(); 
		}

		private bool EquipmentExists(int id)
		{
			return _context.Equipments.Any(e => e.Id == id);
		}
	}
}