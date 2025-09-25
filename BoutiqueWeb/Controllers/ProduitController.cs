using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/produit")]
public class ProduitController : ControllerBase
{
    private readonly DataContext _context;

    public ProduitController(DataContext context)
    {
        _context = context;
    }

    // GET: api/produit
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProduitDTO>>> GetProduits()
    {
        // Get produits and related lists
        var produits = _context.Produits.Select(x => new ProduitDTO(x));
        return await produits.ToListAsync();
    }

    // GET: api/produit/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<ProduitDTO>> GetProduit(int id)
    {
        var produit = await _context.Produits.SingleOrDefaultAsync(t => t.Id == id);

        if (produit == null)
        {
            return NotFound();
        }

        return new ProduitDTO(produit);
    }

    // POST: api/produit
    [HttpPost("{id}")]
    public async Task<ActionResult<Produit>> PostProduit(ProduitDTO produitDTO)
    {
        try
        {
            Produit produit = new(produitDTO);

            _context.Produits.Add(produit);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetProduit),
                new { id = produit.Id },
                new ProduitDTO(produit)
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // PUT: api/produit/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> PutProduit(int id, ProduitDTO produitDTO)
    {
        if (id != produitDTO.Id)
        {
            return BadRequest(
                "L'ID rentré ne correspond pas à l'ID du produit que vous souhaitez modifier"
            );
        }

        try
        {
            Produit produit = new(produitDTO);

            _context.Entry(produit).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Produits.Any(m => m.Id == id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    // DELETE: api/produit/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduit(int id)
    {
        var produit = await _context.Produits.FindAsync(id);

        if (produit == null)
        {
            return NotFound();
        }

        _context.Produits.Remove(produit);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
