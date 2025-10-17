using System;

namespace GarageApp_AmroucheNorris
{
    // Classe représentant un moteur
    internal class Moteur
    {
        // Variable static pour générer automatiquement les IDs
        private static int compteurId = 1;

        // ID unique du moteur
        public int Id { get; private set; }

        // Type du moteur : diesel, essence, hybride, électrique
        public string Type { get; set; }

        // Puissance du moteur
        public double Puissance { get; set; }

        // Constructeur
        public Moteur(string type, double puissance)
        {
            // Ici j'assigne un ID unique et j'incrémente le compteur
            Id = compteurId++;
            Type = type;
            Puissance = puissance;
        }

        // Méthode pour afficher les informations du moteur
        public void AfficherInfos()
        {
            Console.WriteLine($"Moteur ID : {Id}");
            Console.WriteLine($"Type : {Type}");
            Console.WriteLine($"Puissance : {Puissance}");
        }
    }
}