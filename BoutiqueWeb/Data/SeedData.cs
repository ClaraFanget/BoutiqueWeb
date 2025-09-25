public static class SeedData
{
    // Test data for part 1 and 2
    public static void Seed()
    {
        //Changer le nom
        using var context = new DataContext();
        // Look for existing content

        //Changer le nom
        if (context.Clients.Any())
        {
            return; // DB already filled
        }

        if (context.Produits.Any())
        {
            return; // DB already filled
        }

        if (context.Commandes.Any())
        {
            return; // DB already filled
        }

        //Création Client
        Client carson = new()
        {
            Prenom = "Alexander",
            Nom = "Carson",
            Adresse = "20 rue de l'Étoile",
        };
        context.Add(carson);

        Client strub = new()
        {
            Prenom = "Élise",
            Nom = "Strub",
            Adresse = "29 rue Bontemps",
        };
        context.Add(strub);

        Client fanget = new()
        {
            Prenom = "Clara",
            Nom = "Fanget",
            Adresse = "20 rue Sainte Catherine",
        };
        context.Add(fanget);

        //Création Produit
        Produit table = new()
        {
            Nom = "Table en bois",
            Prix = 10,
            Type = TypeProduit.Mobilier,
        };
        context.Add(table);

        Produit chaise = new()
        {
            Nom = "Chaise en cuir",
            Prix = 50,
            Type = TypeProduit.Mobilier,
        };
        context.Add(chaise);

        Produit ordinateur = new()
        {
            Nom = "Ordinateur",
            Prix = 950,
            Type = TypeProduit.Bureautique,
        };
        context.Add(ordinateur);

        //Création Commande
        Commande commande1 = new()
        {
            Client = fanget,
            Produit = ordinateur,
            Quantite = 3,
            Date = DateTime.Parse("2024-09-01"),
        };
        context.Add(commande1);

        Commande commande2 = new()
        {
            Client = strub,
            Produit = chaise,
            Quantite = 4,
            Date = DateTime.Parse("2024-10-12"),
        };
        context.Add(commande2);
        Commande commande3 = new()
        {
            Client = carson,
            Produit = table,
            Quantite = 50,
            Date = DateTime.Parse("2024-11-02"),
        };
        context.Add(commande3);

        Commande commande4 = new()
        {
            Client = fanget,
            Produit = ordinateur,
            Quantite = 1,
            Date = DateTime.Parse("2025-01-04"),
        };
        context.Add(commande4);

        // Commit changes into DB
        context.SaveChanges();
    }
}
