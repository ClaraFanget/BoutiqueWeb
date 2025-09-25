public class Commande
{
    public int Id { get; set; }
    public int Quantite { get; set; }
    public Client Client { get; set; } = null!;
    public Produit Produit { get; set; } = null!;
    public DateTime Date { get; set; }

    public Commande() { }

    public Commande(CommandeDTO commandeDTO)
    {
        if (commandeDTO.Id < 0)
        {
            throw new ArgumentException("L'ID doit être supérieur à 0 !");
        }
        if (commandeDTO.Quantite <= 0)
        {
            throw new ArgumentException("La quantité doit être strictement supérieure à 0 !");
        }
        if (
            !DateTime.TryParseExact(
                commandeDTO.Date,
                "yyyy-MM-dd",
                null,
                System.Globalization.DateTimeStyles.None,
                out DateTime parsedDate
            )
        )
        {
            throw new ArgumentException("La date doit être au format 'yyyy-MM-dd' !");
        }
        Id = commandeDTO.Id;
        Quantite = commandeDTO.Quantite;

        Date = parsedDate;
    }

    public decimal GetPrix()
    {
        decimal prix = Produit.Prix * Quantite;
        return prix;
    }

    public static int GetNbCommandes(IEnumerable<Commande> commandes, int produitId)
    {
        return commandes.Where(cmd => cmd.Produit.Id == produitId).Count();
    }

    public static int GetNbCommandes(IEnumerable<Commande> commandes)
    {
        return commandes.Count();
    }

    public static int GetNbClients(IEnumerable<Commande> commandes, int produitId)
    {
        return commandes
            .Where(cmd => cmd.Produit.Id == produitId)
            .Select(cmd => cmd.Client.Id)
            .Distinct()
            .Count();
    }

    public static int GetNbClients(IEnumerable<Commande> commandes)
    {
        return commandes.Select(cmd => cmd.Client.Id).Distinct().Count();
    }

    // Fonction pour obtenir la quantité totale commandée pour un produit donné
    public static int GetTotalQuantite(IEnumerable<Commande> commandes, int produitId)
    {
        return commandes.Where(cmd => cmd.Produit.Id == produitId).Sum(cmd => cmd.Quantite);
    }

    public static decimal GetTotal(IEnumerable<Commande> commandes)
    {
        return commandes.Sum(c => c.GetPrix());
    }

    public static string? GetDerniereCommande(IEnumerable<Commande> commandes, int produitId)
    {
        var commandesProduit = commandes.Where(cmd => cmd.Produit.Id == produitId);
        return commandesProduit.Any()
            ? commandesProduit.Max(cmd => cmd.Date).ToString("yyyy-MM-dd")
            : null;
    }

    public IEnumerable<IGrouping<DateTime, Commande>> GroupCommandesByDate(
        IEnumerable<Commande> commandes
    )
    {
        return commandes.GroupBy(c => c.Date).OrderByDescending(g => g.Key);
    }

    public static IEnumerable<Commande> GetCommandesFiltrees(
        IEnumerable<Commande> commandes,
        DateTime? apres,
        TypeProduit? typeProduit = null
    )
    {
        var filteredCommandes = commandes;

        if (apres.HasValue)
        {
            filteredCommandes = filteredCommandes.Where(c => c.Date >= apres.Value);
        }

        if (typeProduit.HasValue)
        {
            filteredCommandes = filteredCommandes.Where(c => c.Produit.Type == typeProduit.Value);
        }

        return filteredCommandes;
    }
}
