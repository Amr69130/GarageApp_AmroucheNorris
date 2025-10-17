using System;
using System.Collections.Generic;

namespace GarageApp_AmroucheNorris
{
    // Classe mère pour tous les types de véhicules
    internal abstract class Vehicule
    {
        // Variable static pour générer automatiquement les IDs
        private static int compteurId = 1;

        // ID unique du véhicule
        public int Id { get; private set; }

        // Nom du véhicule
        public string Nom { get; set; }

        // Prix du véhicule hors options et taxe
        public double Prix { get; set; }

        // Marque du véhicule
        public string Marque { get; set; }

        // Moteur du véhicule
        public Moteur Moteur { get; set; }

        // Liste des options du véhicule
        public List<Option> Options { get; set; } = new List<Option>();

        // Constructeur
        public Vehicule(string nom, double prix, string marque, Moteur moteur)
        {
            // On assigne un ID automatiquement et on incrémente le compteur
            Id = compteurId++;
            Nom = nom;
            Prix = prix;
            Marque = marque;
            Moteur = moteur;
        }

        // Méthode pour afficher les informations de base du véhicule
        public virtual void AfficherInfos()
        {
            Console.WriteLine($"ID : {Id}");
            Console.WriteLine($"Nom : {Nom}");
            Console.WriteLine($"Prix : {Prix} €");
            Console.WriteLine($"Marque : {Marque}");
            Moteur.AfficherInfos();
            Console.WriteLine("Options :");
            foreach (var option in Options)
            {
                option.AfficherInfos();
            }
        }

        // Méthode pour ajouter une option
        public void AjouterOption(Option option)
        {
            // Ici j'ajoute l'option à la liste
            Options.Add(option);
        }

        // Méthode pour connaître le prix total hors taxe
        public double PrixHorsTaxe()
        {
            double totalOptions = 0;
            foreach (var option in Options)
            {
                // ici je parcours toutes les options pour sommer leurs prix
                totalOptions += option.Prix;
            }
            return Prix + totalOptions;
        }

        // Méthode abstraite pour calculer la taxe (sera définie dans les classes filles)
        public abstract double CalculerTaxe();

        // Méthode pour connaître le prix total du véhicule
        public double PrixTotal()
        {
            return PrixHorsTaxe() + CalculerTaxe();
        }
    }
}
