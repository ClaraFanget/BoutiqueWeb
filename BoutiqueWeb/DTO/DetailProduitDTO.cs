public class DetailProduitDTO
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    public decimal Total { get; set; }

    public DetailProduitDTO() { }

    public DetailProduitDTO(List<Commande> commande)
    {
        Id = commande.First().Produit.Id;
        Nom = commande.First().Produit.Nom;
        Total = commande.Sum(commande => commande.GetPrix());
    }
}
