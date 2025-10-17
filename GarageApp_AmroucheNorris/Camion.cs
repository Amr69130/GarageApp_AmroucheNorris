using System;

namespace GarageApp_AmroucheNorris
{
    // Classe représentant un camion, qui hérite de Vehicule
    internal class Camion : Vehicule
    {
        // Nombre d'essieux
        public int NombreEssieux { get; set; }

        // Poids de chargement en tonnes
        public double PoidsChargement { get; set; }

        // Volume de chargement en m3
        public double VolumeChargement { get; set; }

        // Constructeur
        public Camion(string nom, double prix, string marque, Moteur moteur,
            int nombreEssieux, double poidsChargement, double volumeChargement)
            : base(nom, prix, marque, moteur) // j'appelle le constructeur de la classe mère
        {
            NombreEssieux = nombreEssieux;
            PoidsChargement = poidsChargement;
            VolumeChargement = volumeChargement;
        }

        // Méthode pour calculer la taxe spécifique à un camion
        public override double CalculerTaxe()
        {
            // Ici je calcule la taxe : nombre d'essieux * 50 €
            return NombreEssieux * 50;
        }

        // Méthode pour afficher toutes les informations du camion
        public override void AfficherInfos()
        {
            base.AfficherInfos(); // j'affiche les infos communes de Vehicule
            Console.WriteLine($"Nombre d'Essieux : {NombreEssieux}");
            Console.WriteLine($"Poids de Chargement : {PoidsChargement} tonnes");
            Console.WriteLine($"Volume de Chargement : {VolumeChargement} m3");
        }
    }
}