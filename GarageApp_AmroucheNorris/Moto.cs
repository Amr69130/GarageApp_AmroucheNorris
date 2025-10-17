using System;

namespace GarageApp_AmroucheNorris
{
    // Classe représentant une moto, qui hérite de Vehicule
    internal class Moto : Vehicule
    {
        // Cylindrée de la moto en cm3
        public int Cylindree { get; set; }

        // Constructeur
        public Moto(string nom, double prix, string marque, Moteur moteur, int cylindree)
            : base(nom, prix, marque, moteur) // j'appelle le constructeur de la classe mère
        {
            Cylindree = cylindree;
        }

        // Méthode pour calculer la taxe spécifique à une moto
        public override double CalculerTaxe()
        {
            // Ici je calcule la taxe : cylindrée * 0,3 € et je prends la partie entière
            return Math.Floor(Cylindree * 0.3);
        }

        // Méthode pour afficher toutes les informations de la moto
        public override void AfficherInfos()
        {
            base.AfficherInfos(); // j'affiche les infos communes de Vehicule
            Console.WriteLine($"Cylindrée : {Cylindree} cm3");
        }
    }
}