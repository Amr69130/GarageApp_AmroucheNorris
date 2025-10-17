using System;

namespace GarageApp_AmroucheNorris
{
    // Classe représentant une voiture, qui hérite de Vehicule
    internal class Voiture : Vehicule
    {
        // Puissance fiscale en chevaux
        public int PuissanceFiscale { get; set; }

        // Nombre de portes
        public int NombrePortes { get; set; }

        // Nombre de sièges
        public int NombreSieges { get; set; }

        // Taille du coffre en m3
        public double TailleCoffre { get; set; }

        // Constructeur
        public Voiture(string nom, double prix, string marque, Moteur moteur,
            int puissanceFiscale, int nombrePortes, int nombreSieges, double tailleCoffre)
            : base(nom, prix, marque, moteur) // j'appelle le constructeur de la classe mère
        {
            PuissanceFiscale = puissanceFiscale;
            NombrePortes = nombrePortes;
            NombreSieges = nombreSieges;
            TailleCoffre = tailleCoffre;
        }

        // Méthode pour calculer la taxe spécifique à une voiture
        public override double CalculerTaxe()
        {
            // Ici je calcule la taxe : puissance fiscale * 10 €
            return PuissanceFiscale * 10;
        }

        // Méthode pour afficher toutes les informations de la voiture
        public override void AfficherInfos()
        {
            base.AfficherInfos(); // j'affiche les infos communes de Vehicule
            Console.WriteLine($"Puissance Fiscale : {PuissanceFiscale} CV");
            Console.WriteLine($"Nombre de Portes : {NombrePortes}");
            Console.WriteLine($"Nombre de Sièges : {NombreSieges}");
            Console.WriteLine($"Taille du Coffre : {TailleCoffre} m3");
        }
    }
}