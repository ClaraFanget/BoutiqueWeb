using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/gestion")]
public class GestionController : ControllerBase
{
    private readonly DataContext _context;

    public GestionController(DataContext context)
    {
        _context = context;
    }

    // GET: api/gestion/client
    [HttpGet("client")]
    public async Task<ActionResult<IEnumerable<DetailClientDTO>>> GetClients()
    {
        var commandes = _context.Commandes.Include(c => c.Client).Include(c => c.Produit).ToList();
        var detailClientsDTO = _context
            .Clients.Select(c => new DetailClientDTO(c, commandes))
            .ToListAsync();
        return await detailClientsDTO;
    }

    // GET: api/gestion/client/{id}
    [HttpGet("client/{id}")]
    public async Task<ActionResult<DetailClientDTO>> GetClient(int id)
    {
        var commandes = await _context
            .Commandes.Include(c => c.Client)
            .Include(c => c.Produit)
            .Where(c => c.Client.Id == id)
            .ToListAsync();

        var client = await _context.Clients.FindAsync(id);

        if (client == null)
        {
            return NotFound($"Client avec l'ID {id} introuvable.");
        }

        var detailClientDTO = new DetailClientDTO(client, commandes);

        return Ok(detailClientDTO);
    }

    // GET: api/gestion/produit
    [HttpGet("produit")]
    public async Task<ActionResult<IEnumerable<GestionProduitDTO>>> GetProduits()
    {
        var commandes = await _context
            .Commandes.Include(c => c.Client)
            .Include(c => c.Produit)
            .ToListAsync();

        var produits = await _context.Produits.ToListAsync();

        var gestionProduitsDTO = produits.Select(p => new GestionProduitDTO(p, commandes)).ToList();

        return Ok(gestionProduitsDTO);
    }

    [HttpGet("produit/{id}")]
    public async Task<ActionResult<GestionProduitDTO>> GetProduit(int id)
    {
        var produit = await _context.Produits.FindAsync(id);

        if (produit == null)
        {
            return NotFound($"Produit avec l'ID {id} introuvable.");
        }

        var commandes = await _context
            .Commandes.Include(cmd => cmd.Client)
            .Include(cmd => cmd.Produit)
            .ToListAsync();

        var gestionProduitDTO = new GestionProduitDTO(produit, commandes);

        return Ok(gestionProduitDTO);
    }

    // GET: api/gestion/commande
    [HttpGet("commande")]
    public IActionResult GetCommandes([FromQuery] string? type, [FromQuery] DateTime? dateApres)
    {
        IEnumerable<Commande> commandes = _context
            .Commandes.Include(c => c.Produit)
            .Include(c => c.Client);

        // Convert the type string to TypeProduit if valid
        TypeProduit? typeProduit = null;
        if (!string.IsNullOrEmpty(type))
        {
            if (Enum.TryParse<TypeProduit>(type, true, out var parsedType))
            {
                typeProduit = parsedType;
            }
            else
            {
                return BadRequest($"TypeProduit invalide : {type}");
            }
        }

        // Filter commandes
        commandes = Commande.GetCommandesFiltrees(commandes, dateApres, typeProduit);

        var commandesParDate = commandes.GroupBy(c => c.Date.Date).OrderByDescending(g => g.Key);

        var result = commandesParDate.Select(g => new DetailCommandeDTO(g.Key, g)).ToList();

        return Ok(result);
    }
}
