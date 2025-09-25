using System.Text.Json.Serialization;

public class DetailCommandeDTO
{
    public string Date { get; set; } = null!;

    [JsonPropertyName("nombre_commandes")]
    public int NombreCommandes { get; set; }

    [JsonPropertyName("nombre_clients")]
    public int NombreClients { get; set; }

    [JsonPropertyName("total_commande")]
    public decimal Total { get; set; }

    public DetailCommandeDTO(DateTime date, IEnumerable<Commande> commandes)
    {
        Date = date.ToString("yyyy-MM-dd");
        NombreCommandes = Commande.GetNbCommandes(commandes);
        NombreClients = Commande.GetNbClients(commandes);
        Total = Commande.GetTotal(commandes);
    }
}
