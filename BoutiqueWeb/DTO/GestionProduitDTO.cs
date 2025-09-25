using System.Text.Json.Serialization;

public class GestionProduitDTO
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    public int Clients { get; set; }
    public int Commandes { get; set; }
    public int Quantite { get; set; }

    [JsonPropertyName("derniere_commande")]
    public string? DerniereCommande { get; set; }

    public GestionProduitDTO() { }

    public GestionProduitDTO(Produit produit, IEnumerable<Commande> commandes)
    {
        Id = produit.Id;
        Nom = produit.Nom;
        Commandes = Commande.GetNbCommandes(commandes, produit.Id);
        Clients = Commande.GetNbClients(commandes, produit.Id);
        Quantite = Commande.GetTotalQuantite(commandes, produit.Id);
        DerniereCommande = Commande.GetDerniereCommande(commandes, produit.Id);
    }
}
