public class DetailClientDTO
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    public List<DetailProduitDTO> Produits { get; set; } = new();

    public DetailClientDTO() { }

    public DetailClientDTO(Client client, IEnumerable<Commande> commandes)
    {
        Id = client.Id;
        Nom = client.Nom;
        Produits = Produit.GetProduits(commandes, client.Id);
    }
}
