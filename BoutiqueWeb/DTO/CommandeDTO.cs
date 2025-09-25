using System.Text.Json.Serialization;

public class CommandeDTO
{
    public int Id { get; set; }

    [JsonPropertyName("client_id")]
    public int ClientId { get; set; }

    [JsonPropertyName("produit_id")]
    public int ProduitId { get; set; }
    public int Quantite { get; set; }
    public string Date { get; set; } = null!;

    public CommandeDTO() { }

    public CommandeDTO(Commande commande)
    {
        Id = commande.Id;
        Quantite = commande.Quantite;
        ClientId = commande.Client.Id;
        ProduitId = commande.Produit.Id;
        Date = commande.Date.ToString("yyyy-MM-dd");
    }
}
