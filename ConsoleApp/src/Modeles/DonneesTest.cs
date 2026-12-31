namespace ECommerce.Modeles;

public static class DonneesTest
{
    public static List<Entrepot> CreerEntrepots()
    {
        return new List<Entrepot>
        {
            new Entrepot(1, "Entrepôt Paris Nord", "Paris"),
            new Entrepot(2, "Entrepôt Lyon Est", "Lyon"),
            new Entrepot(3, "Entrepôt Bordeaux Lac", "Bordeaux"),
            new Entrepot(4, "Entrepôt Lille Centre", "Lille")
        };
    }

    public static List<Transporteur> CreerTransporteurs()
    {
        return new List<Transporteur>
        {
            new Transporteur(11, "Rapidéo", 9.90m, 1),
            new Transporteur(12, "TransLogis", 6.50m, 3),
            new Transporteur(13, "ÉcoColis", 3.90m, 5)
        };
    }

    public static List<Produit> CreerProduits()
    {
        return new List<Produit>
        {
            new Produit(101, "Ordinateur portable", "Informatique", 899.00m, 780.00m),
            new Produit(102, "Clavier mécanique", "Informatique", 79.90m, 42.00m),
            new Produit(103, "Souris sans fil", "Informatique", 24.90m, 9.50m),
            new Produit(104, "Cafetière", "Maison", 59.90m, 38.00m),
            new Produit(105, "Lampe de bureau", "Maison", 34.90m, 14.00m),
            new Produit(106, "Tapis de yoga", "Sport", 29.90m, 11.00m),
            new Produit(107, "Haltères 10 kg", "Sport", 44.90m, 33.00m),
            new Produit(108, "Sac à dos", "Sport", 69.90m, 31.00m),
            new Produit(109, "Puzzle 1000 pièces", "Jeux", 17.90m, 7.00m),
            new Produit(110, "Jeu de société", "Jeux", 39.90m, 21.00m)
        };
    }

    public static List<Stock> CreerStocks()
    {
        return new List<Stock>
        {
            new Stock(1, 101, 15),
            new Stock(1, 102, 40),
            new Stock(1, 103, 80),
            new Stock(1, 104, 25),
            new Stock(1, 105, 30),
            new Stock(1, 106, 50),
            new Stock(1, 107, 3),
            new Stock(1, 108, 35),
            new Stock(1, 109, 60),
            new Stock(1, 110, 45),

            new Stock(2, 101, 10),
            new Stock(2, 102, 6),
            new Stock(2, 103, 70),
            new Stock(2, 104, 20),
            new Stock(2, 105, 0),
            new Stock(2, 106, 40),
            new Stock(2, 107, 25),
            new Stock(2, 108, 30),
            new Stock(2, 109, 55),
            new Stock(2, 110, 35),

            new Stock(3, 101, 5),
            new Stock(3, 102, 25),
            new Stock(3, 103, 60),
            new Stock(3, 104, 15),
            new Stock(3, 105, 20),
            new Stock(3, 106, 45),
            new Stock(3, 107, 15),
            new Stock(3, 108, 25),
            new Stock(3, 109, 50),
            new Stock(3, 110, 30),

            new Stock(4, 101, 8),
            new Stock(4, 102, 20),
            new Stock(4, 103, 65),
            new Stock(4, 104, 18),
            new Stock(4, 105, 22),
            new Stock(4, 106, 35),
            new Stock(4, 107, 12),
            new Stock(4, 108, 28),
            new Stock(4, 109, 40),
            new Stock(4, 110, -5),

            new Stock(1, 998, 12)
        };
    }

    public static List<Commande> CreerCommandes()
    {
        return new List<Commande>
        {
            new Commande(1001, new DateTime(2026, 11, 2), 1, 101, 11, 2, StatutCommande.Livree),
            new Commande(1002, new DateTime(2026, 11, 3), 2, 103, 13, 10, StatutCommande.Livree),
            new Commande(1003, new DateTime(2026, 11, 4), 3, 106, 12, 5, StatutCommande.Livree),
            new Commande(1004, new DateTime(2026, 11, 6), 4, 109, 13, 8, StatutCommande.Livree),
            new Commande(1005, new DateTime(2026, 11, 7), 1, 108, 12, 4, StatutCommande.Livree),
            new Commande(1006, new DateTime(2026, 11, 9), 2, 104, 11, 3, StatutCommande.Annulee),
            new Commande(1007, new DateTime(2026, 11, 12), 3, 110, 12, 6, StatutCommande.Livree),
            new Commande(1008, new DateTime(2026, 11, 14), 1, 103, 13, 15, StatutCommande.Livree),
            new Commande(1009, new DateTime(2026, 11, 16), 4, 102, 11, 3, StatutCommande.Livree),
            new Commande(1010, new DateTime(2026, 11, 18), 2, 107, 12, 4, StatutCommande.Livree),
            new Commande(1011, new DateTime(2026, 11, 20), 1, 105, 13, 6, StatutCommande.Livree),
            new Commande(1012, new DateTime(2026, 11, 23), 3, 102, 11, 2, StatutCommande.Annulee),
            new Commande(1013, new DateTime(2026, 11, 25), 4, 101, 11, 1, StatutCommande.Livree),
            new Commande(1014, new DateTime(2026, 11, 27), 2, 108, 12, 7, StatutCommande.Livree),
            new Commande(1015, new DateTime(2026, 11, 28), 1, 109, 13, 12, StatutCommande.Livree),

            new Commande(1016, new DateTime(2026, 12, 1), 3, 103, 13, 9, StatutCommande.Livree),
            new Commande(1017, new DateTime(2026, 12, 2), 1, 102, 11, 5, StatutCommande.Livree),
            new Commande(1018, new DateTime(2026, 12, 4), 4, 106, 12, 7, StatutCommande.Livree),
            new Commande(1019, new DateTime(2026, 12, 5), 2, 101, 11, 2, StatutCommande.Expediee),
            new Commande(1020, new DateTime(2026, 12, 7), 1, 110, 12, 5, StatutCommande.Expediee),
            new Commande(1021, new DateTime(2026, 12, 9), 3, 108, 13, 3, StatutCommande.Expediee),
            new Commande(1022, new DateTime(2026, 12, 10), 4, 104, 12, 2, StatutCommande.Annulee),
            new Commande(1023, new DateTime(2026, 12, 12), 2, 109, 13, 10, StatutCommande.Expediee),
            new Commande(1024, new DateTime(2026, 12, 14), 1, 104, 11, 4, StatutCommande.Validee),
            new Commande(1025, new DateTime(2026, 12, 15), 3, 105, 12, 5, StatutCommande.Validee),
            new Commande(1026, new DateTime(2026, 12, 17), 4, 108, 11, 6, StatutCommande.Validee),
            new Commande(1027, new DateTime(2026, 12, 18), 2, 102, 12, 4, StatutCommande.EnAttente),
            new Commande(1028, new DateTime(2026, 12, 20), 1, 107, 13, 3, StatutCommande.EnAttente),
            new Commande(1029, new DateTime(2026, 12, 21), 3, 109, 11, 6, StatutCommande.EnAttente),
            new Commande(1030, new DateTime(2026, 12, 22), 2, 102, 12, 4, StatutCommande.EnAttente),

            new Commande(1031, new DateTime(2026, 12, 22), 1, 999, 11, 2, StatutCommande.EnAttente),
            new Commande(1032, new DateTime(2026, 12, 22), 999, 102, 12, 1, StatutCommande.EnAttente),
            new Commande(1033, new DateTime(2026, 12, 22), 2, 106, 999, 3, StatutCommande.EnAttente),
            new Commande(1034, new DateTime(2026, 12, 23), 2, 105, 13, 2, StatutCommande.EnAttente),
            new Commande(1035, new DateTime(2026, 12, 23), 3, 101, 11, 20, StatutCommande.EnAttente),
            new Commande(1036, new DateTime(2026, 12, 23), 4, 110, 12, 1, StatutCommande.EnAttente),
            new Commande(1037, new DateTime(2026, 12, 23), 1, 106, 13, 0, StatutCommande.EnAttente),
            new Commande(1038, new DateTime(2026, 12, 23), 3, 104, 12, -3, StatutCommande.EnAttente)
        };
    }
}
