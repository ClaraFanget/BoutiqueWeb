using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/client")]
public class ClientController : ControllerBase
{
    private readonly DataContext _context;

    public ClientController(DataContext context)
    {
        _context = context;
    }

    // GET: api/client
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientDTO>>> GetClients()
    {
        var clients = _context.Clients.Select(x => new ClientDTO(x));
        if (clients == null)
        {
            return NotFound();
        }
        return await clients.ToListAsync();
    }

    // GET: api/client/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<ClientDTO>> GetClient(int id)
    {
        var client = await _context.Clients.SingleOrDefaultAsync(t => t.Id == id);

        if (client == null)
        {
            return NotFound();
        }

        return new ClientDTO(client);
    }

    // POST: api/client
    [HttpPost]
    public async Task<ActionResult<Client>> PostClient(ClientDTO clientDTO)
    {
        try
        {
            if (_context.Clients.Any(c => c.Id == clientDTO.Id))
            {
                return BadRequest("L'ID existe déjà dans la base de données !");
            }
            Client client = new(clientDTO);

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            return CreatedAtAction(
                nameof(GetClient),
                new { id = client.Id },
                new ClientDTO(client)
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // PUT: api/client/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> PutClient(int id, ClientDTO clientDTO)
    {
        if (id != clientDTO.Id)
        {
            return BadRequest(
                "L'ID rentré ne correspond pas à l'ID du client que vous souhaitez modifier"
            );
        }

        try
        {
            Client client = new(clientDTO);

            _context.Entry(client).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Clients.Any(m => m.Id == id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    // DELETE: api/client/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClient(int id)
    {
        var client = await _context.Clients.FindAsync(id);

        if (client == null)
        {
            return NotFound();
        }

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
