using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BoutiqueWeb.UniTests
{
    [TestClass]
    public class CommandeTests
    {
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Test_CommandeQuantiteInvalide()
        {
            var c = new CommandeDTO();
            c.Quantite = 0;
            var commande = new Commande(c);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Test_ProduitPrixNegatif()
        {
            var produitDTO = new ProduitDTO
            {
                Id = 1,
                Nom = "Produit1",
                Prix = -10.0m,
                Type = "Mobilier",
            };

            var produit = new Produit(produitDTO);
        }

        [TestMethod]
        public void Test_GetPrix()
        {
            var p = new Produit() { Prix = 9.99m };
            var c = new Commande() { Produit = p, Quantite = 10 };

            var prix = c.GetPrix();

            Assert.AreEqual(99.9m, prix);
        }

        [TestMethod]
        public void Test_GetNbCommandes()
        {
            var produit = new Produit
            {
                Id = 1,
                Nom = "Produit1",
                Prix = 100.0m,
                Type = TypeProduit.Mobilier,
            };
            var commandes = new List<Commande>
            {
                new Commande
                {
                    Id = 1,
                    Quantite = 1,
                    Produit = produit,
                },
                new Commande
                {
                    Id = 2,
                    Quantite = 2,
                    Produit = produit,
                },
            };

            var nbCommandes = Commande.GetNbCommandes(commandes, produit.Id);

            Assert.AreEqual(nbCommandes, 2);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Test_ProduitIdInvalide()
        {
            var produitDTO = new ProduitDTO
            {
                Id = -1,
                Nom = "Produit1",
                Prix = 100.0m,
                Type = "Mobilier",
            };

            var produit = new Produit(produitDTO);
        }

        [TestMethod]
        public void Test_GetTotalQuantite()
        {
            var produit = new Produit
            {
                Id = 1,
                Nom = "Produit1",
                Prix = 100.0m,
                Type = TypeProduit.Mobilier,
            };
            var commandes = new List<Commande>
            {
                new Commande
                {
                    Id = 1,
                    Quantite = 2,
                    Produit = produit,
                },
                new Commande
                {
                    Id = 2,
                    Quantite = 3,
                    Produit = produit,
                },
            };

            var totalQuantite = Commande.GetTotalQuantite(commandes, produit.Id);

            Assert.AreEqual(totalQuantite, 5);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Test_ClientNomInvalide()
        {
            var clientDTO = new ClientDTO
            {
                Id = 1,
                Nom = "Client1@",
                Prenom = "Prenom1",
                Adresse = "Adresse1",
            };

            var client = new Client(clientDTO);
        }

        [TestMethod]
        public void Test_GetDerniereCommande()
        {
            var produit = new Produit
            {
                Id = 1,
                Nom = "Produit1",
                Prix = 100.0m,
                Type = TypeProduit.Mobilier,
            };
            var commandes = new List<Commande>
            {
                new Commande
                {
                    Id = 1,
                    Quantite = 2,
                    Produit = produit,
                    Date = new DateTime(2025, 01, 01),
                },
                new Commande
                {
                    Id = 2,
                    Quantite = 3,
                    Produit = produit,
                    Date = new DateTime(2025, 01, 05),
                },
            };

            var derniereCommande = Commande.GetDerniereCommande(commandes, produit.Id);

            Assert.AreEqual(derniereCommande, "2025-01-05");
        }

        [TestMethod]
        public void Test_GetCommandesFiltreesParDate()
        {
            var commandes = new List<Commande>
            {
                new Commande
                {
                    Id = 1,
                    Quantite = 1,
                    Date = new DateTime(2025, 01, 01),
                },
                new Commande
                {
                    Id = 2,
                    Quantite = 2,
                    Date = new DateTime(2025, 01, 05),
                },
                new Commande
                {
                    Id = 3,
                    Quantite = 3,
                    Date = new DateTime(2025, 01, 10),
                },
            };

            var commandesApres = Commande.GetCommandesFiltrees(
                commandes,
                new DateTime(2025, 01, 05)
            );

            Assert.AreEqual(commandesApres.Count(), 2);
        }

        [TestMethod]
        public void Test_GetNbClients()
        {
            var client1 = new Client { Id = 1, Nom = "Client1" };
            var client2 = new Client { Id = 2, Nom = "Client2" };
            var produit = new Produit
            {
                Id = 1,
                Nom = "Produit1",
                Prix = 100m,
            };

            var commandes = new List<Commande>
            {
                new Commande
                {
                    Id = 1,
                    Quantite = 2,
                    Produit = produit,
                    Client = client1,
                    Date = DateTime.Now,
                },
                new Commande
                {
                    Id = 2,
                    Quantite = 3,
                    Produit = produit,
                    Client = client2,
                    Date = DateTime.Now,
                },
                new Commande
                {
                    Id = 3,
                    Quantite = 1,
                    Produit = produit,
                    Client = client1,
                    Date = DateTime.Now,
                },
            };
            var nbClients = Commande.GetNbClients(commandes, produit.Id);

            Assert.AreEqual(2, nbClients);
        }
    }
}
