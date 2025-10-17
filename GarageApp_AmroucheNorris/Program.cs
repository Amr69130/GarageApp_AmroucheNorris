using System;
using System.Collections.Generic;

namespace GarageApp_AmroucheNorris
{
    class Program
    {
        static void Main(string[] args)
        {
            // en tout premier je met ce qui permet d'afficher correctement les caractères spéciaux dans le terminal (€ par exemple)
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            // Ici je crée le garage
            Garage monGarage = new Garage("Garage Amrouche", "123 rue de la POO");

            // Ici je crée quelques moteurs
            Moteur moteurEssence = new Moteur("Essence", 100);
            Moteur moteurDiesel = new Moteur("Diesel", 150);

            // Ici j'ajoute les moteurs au garage
            monGarage.AjouterMoteur(moteurEssence);
            monGarage.AjouterMoteur(moteurDiesel);

            // Ici je crée quelques options
            Option optionGPS = new Option("GPS", 300);
            Option optionClim = new Option("Climatisation", 500);

            // Ici j'ajoute les options au garage
            monGarage.AjouterOption(optionGPS);
            monGarage.AjouterOption(optionClim);

            // Console.WriteLine("Le garage et les premiers test sont crées!");
            
            // Ici je crée une voiture
            Voiture voiture1 = new Voiture(
                nom: "Clio",
                prix: 15000,
                marque: "Renault",
                moteur: moteurEssence,
                puissanceFiscale: 7,
                nombrePortes: 5,
                nombreSieges: 5,
                tailleCoffre: 0.35
            );

// Ici j'ajoute des options à la voiture
            voiture1.AjouterOption(optionGPS);
            voiture1.AjouterOption(optionClim);

// Ici j'ajoute la voiture au garage
            monGarage.AjouterVehicule(voiture1);

// Ici je crée un camion
            Camion camion1 = new Camion(
                nom: "Actros",
                prix: 80000,
                marque: "Mercedes",
                moteur: moteurDiesel,
                nombreEssieux: 4,
                poidsChargement: 20,
                volumeChargement: 50
            );

// Ici j'ajoute le camion au garage
            monGarage.AjouterVehicule(camion1);

// Ici je crée une moto
            Moto moto1 = new Moto(
                nom: "MT-07",
                prix: 7000,
                marque: "Yamaha",
                moteur: moteurEssence,
                cylindree: 689
            );

// Ici j'ajoute la moto au garage
            monGarage.AjouterVehicule(moto1);

// Ici j'affiche tous les véhicules du garage
            monGarage.AfficherVehicules();
            
// Ici je trie les véhicules du garage par prix total
            monGarage.TrierVehiculesParPrix();

            Console.WriteLine("\n--- Véhicules triés par prix total ---");

// Ici j'affiche tous les véhicules après le tri
            monGarage.AfficherVehicules();
            
// Ici je crée le menu en passant le garage
            Menu menuGarage = new Menu(monGarage);

// Ici je lance le menu interactif
            menuGarage.Start();

        }
    }
}