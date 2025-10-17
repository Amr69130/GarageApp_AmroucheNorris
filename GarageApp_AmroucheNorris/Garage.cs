using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GarageApp_AmroucheNorris
{
    // ---------------------------------------------
    // Classe représentant un garage
    // ---------------------------------------------
    internal class Garage
    {
        // Nom du garage
        public string Nom { get; set; }

        // Adresse du garage
        public string Adresse { get; set; }

        // Liste des véhicules du garage
        public List<Vehicule> Vehicules { get; set; } = new List<Vehicule>();

        // Liste des moteurs disponibles
        public List<Moteur> Moteurs { get; set; } = new List<Moteur>();

        // Liste des options disponibles
        public List<Option> Options { get; set; } = new List<Option>();

        // ---------------------------------------------
        // Constructeur
        // ---------------------------------------------
        public Garage(string nom = "Garage par défaut", string adresse = "Adresse par défaut")
        {
            Nom = nom;
            Adresse = adresse;
        }

        // ---------------------------------------------
        // Méthodes pour gérer les véhicules, moteurs et options
        // ---------------------------------------------
        public void AjouterVehicule(Vehicule vehicule) => Vehicules.Add(vehicule);

        public void SupprimerVehicule(Vehicule vehicule) => Vehicules.Remove(vehicule);

        public void AjouterMoteur(Moteur moteur) => Moteurs.Add(moteur);

        public void AjouterOption(Option option) => Options.Add(option);

        public void AfficherVehicules()
        {
            Console.WriteLine($"--- Véhicules de {Nom} ---");
            foreach (var vehicule in Vehicules)
            {
                vehicule.AfficherInfos();
                Console.WriteLine("---------------------------");
            }
        }

        public void TrierVehiculesParPrix() =>
            Vehicules.Sort((v1, v2) => v1.PrixTotal().CompareTo(v2.PrixTotal()));

        // ---------------------------------------------
        // Méthodes de sérialisation JSON
        // ---------------------------------------------

        public void SauvegarderGarage(string cheminFichier = "Garage.json")
        {
            // A la base, System.Text.Json ne sait pas "deviner" le vrai type des objets
            // contenus dans une liste de type parent (ici List<Vehicule>).
            // Sans une configuration polymorphe, on perdrait les propriétés spécifiques
            // de Voiture, Moto ou Camion et on ne saurait pas quel type c’est au chargement.
            //
            // Pour éviter cela :
            // 1) Sur la classe Vehicule et ses dérivés, on utilise [JsonPolymorphic] et [JsonDerivedType]
            // 2) Le JSON garde un "$type" indiquant le type réel à la sérialisation

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,                     // JSON lisible
                ReferenceHandler = ReferenceHandler.Preserve // garde les références si besoin
            };

            string json = JsonSerializer.Serialize(this, options);
            File.WriteAllText(cheminFichier, json);

            Console.WriteLine($"✅ Garage sauvegardé dans {cheminFichier}");
        }

        public static Garage ChargerGarage(string cheminFichier = "Garage.json")
        {
            if (!File.Exists(cheminFichier))
            {
                Console.WriteLine("⚠️ Fichier introuvable, chargement annulé.");
                return new Garage();
            }

            string json = File.ReadAllText(cheminFichier);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.Preserve
            };

            // On désérialise en gardant les types réels grâce à la config polymorphe
            Garage? garage = JsonSerializer.Deserialize<Garage>(json, options);

            Console.WriteLine($"✅ Garage chargé depuis {cheminFichier}");
            return garage ?? new Garage();
        }
    }
}
