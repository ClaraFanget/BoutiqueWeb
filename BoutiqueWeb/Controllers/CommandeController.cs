using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/commande")]
public class CommandeController : ControllerBase
{
    private readonly DataContext _context;

    public CommandeController(DataContext context)
    {
        _context = context;
    }

    // GET: api/commande
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CommandeDTO>>> GetCommandes()
    {
        var commandes = _context
            .Commandes.Include(x => x.Client)
            .Include(x => x.Produit)
            .Select(x => new CommandeDTO(x));
        return await commandes.ToListAsync();
    }

    // GET: api/commande/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<CommandeDTO>> GetCommande(int id)
    {
        var commande = await _context
            .Commandes.Include(x => x.Client)
            .Include(x => x.Produit)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (commande == null)
        {
            return NotFound();
        }

        return new CommandeDTO(commande);
    }

    // POST: api/commande
    [HttpPost]
    public async Task<ActionResult<CommandeDTO>> PostEnrollment(CommandeDTO commandeDTO)
    {
        if (commandeDTO == null)
        {
            return BadRequest();
        }
        try
        {
            Commande commande = new(commandeDTO);

            commande.Client = _context.Clients.First(c => c.Id == commandeDTO.ClientId);
            commande.Produit = _context.Produits.First(s => s.Id == commandeDTO.ProduitId);

            _context.Commandes.Add(commande);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetCommande),
                new { id = commande.Id },
                new CommandeDTO(commande)
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // PUT: api/commande/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCommande(int id, CommandeDTO commandeDTO)
    {
        if (id != commandeDTO.Id)
        {
            return BadRequest(
                "L'ID rentré ne correspond pas à l'ID de la commande que vous souhaitez modifier"
            );
        }

        try
        {
            Commande commande = new(commandeDTO);

            _context.Entry(commande).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Commandes.Any(m => m.Id == id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    // DELETE: api/commande/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCommande(int id)
    {
        var commande = await _context.Commandes.FindAsync(id);

        if (commande == null)
        {
            return NotFound();
        }

        _context.Commandes.Remove(commande);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
