using System.Text.Json.Serialization;

public enum TypeProduit
{
    Mobilier,
    Bureautique,
    Electronique,
}

public class Produit
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    public decimal Prix { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public TypeProduit Type { get; set; }

    public Produit() { }

    public Produit(ProduitDTO produitDTO)
    {
        if (produitDTO.Prix < 0)
        {
            throw new ArgumentException("Le prix ne peut pas être négatif !");
        }
        if (produitDTO.Id < 0)
        {
            throw new ArgumentException("L'ID doit être supérieur à 0 !");
        }
        if (!Enum.TryParse(produitDTO.Type, true, out TypeProduit parsedType))
        {
            throw new ArgumentException($"TypeProduit invalide : {produitDTO.Type}");
        }
        Id = produitDTO.Id;
        Nom = produitDTO.Nom;
        Prix = produitDTO.Prix;
        Type = parsedType;
    }

    public static List<DetailProduitDTO> GetProduits(IEnumerable<Commande> commandes, int clientId)
    {
        return commandes
            .Where(cmd => cmd.Client.Id == clientId)
            .GroupBy(cmd => cmd.Produit.Id)
            .Select(g => new DetailProduitDTO
            {
                Id = g.Key,
                Nom = g.First().Produit.Nom,
                Total = g.Sum(cmd => cmd.GetPrix()),
            })
            .ToList();
    }

    public static IEnumerable<Produit> GetProduitsParType(
        IEnumerable<Produit> produits,
        TypeProduit typeProduit
    )
    {
        return produits.Where(p => p.Type == typeProduit);
    }
}
