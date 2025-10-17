using System;

namespace GarageApp_AmroucheNorris
{
    // Classe représentant une option d'un véhicule
    internal class Option
    {
        // Variable static pour générer automatiquement les IDs
        private static int compteurId = 1;

        // ID unique de l'option
        public int Id { get; private set; }

        // Nom de l'option
        public string Nom { get; set; }

        // Prix de l'option
        public double Prix { get; set; }

        // Constructeur
        public Option(string nom, double prix)
        {
            // Ici j'assigne un ID unique et j'incrémente le compteur
            Id = compteurId++;
            Nom = nom;
            Prix = prix;
        }

        // Méthode pour afficher les informations de l'option
        public void AfficherInfos()
        {
            Console.WriteLine($"Option ID : {Id}");
            Console.WriteLine($"Nom : {Nom}");
            Console.WriteLine($"Prix : {Prix} €");
        }
    }
}