using System;

namespace GarageApp_AmroucheNorris
{
    // Exception personnalisée pour le menu
    public class MenuException : Exception
    {
        public MenuException(string message) : base(message)
        {
            // Ici je passe le message à la classe Exception
        }
    }

    // Classe représentant le menu interactif du garage
    internal class Menu
    {
        private Garage garage;

        // Constructeur qui reçoit un garage
        public Menu(Garage garage)
        {
            this.garage = garage;
        }

        // Méthode pour récupérer le choix de l'utilisateur
        private int GetChoix()
        {
            try
            {
                // Ici je lis la saisie de l'utilisateur
                string saisie = Console.ReadLine();

                // Ici je convertis la saisie en int
                return int.Parse(saisie);
            }
            catch (FormatException)
            {
                // Si l'utilisateur ne saisit pas un nombre, je relance l'exception avec un message
                throw new FormatException("Le choix saisi n'est pas un nombre.");
            }
        }

        // Méthode pour vérifier que le choix est valide
        private int GetChoixMenu()
        {
            int choix = GetChoix();

            // Ici je teste si le choix est compris entre 1 et 13
            if (choix < 1 || choix > 13)
            {
                throw new MenuException("Le choix n'est pas compris entre 1 et 13.");
            }

            return choix;
        }

        // Méthode pour lancer le menu et boucler jusqu'à la sortie
        public void Start()
        {
            bool continuer = true;

            while (continuer)
            {
                try
                {
                    // Ici j'affiche le menu
                    Console.WriteLine("\n--- Menu Garage ---");
                    Console.WriteLine("1. Afficher les véhicules");
                    Console.WriteLine("2. Ajouter un véhicule");
                    Console.WriteLine("3. Supprimer un véhicule");
                    Console.WriteLine("4. Sélectionner un véhicule");
                    Console.WriteLine("5. Afficher les options d'un véhicule");
                    Console.WriteLine("6. Ajouter des options à un véhicule");
                    Console.WriteLine("7. Supprimer des options à un véhicule");
                    Console.WriteLine("8. Afficher les options");
                    Console.WriteLine("9. Afficher les marques");
                    Console.WriteLine("10. Afficher les types de moteurs");
                    Console.WriteLine("11. Charger le garage");
                    Console.WriteLine("12. Sauvegarder le garage");
                    Console.WriteLine("13. Quitter l'application");

                    // Ici je récupère le choix de l'utilisateur
                    int choix = GetChoixMenu();

                    // Ici je teste le choix pour effectuer l'action correspondante
                    switch (choix)
                    {
                        case 1:
                            AfficherVehicules();
                            break;
                        case 2:
                            AjouterVehiculeMenu(); // Ici j'appelle la méthode pour ajouter un véhicule
                            break;
                        case 3:
                            SupprimerVehiculeMenu(); // Ici j'appelle la méthode pour supprimer un véhicule
                            break;
                        case 4:
                            SelectionnerVehiculeMenu(); // Ici j'appelle la méthode pour sélectionner un véhicule
                            break;
                        case 5:
                            AfficherOptionsVehiculeMenu(); // Ici j'appelle la méthode pour afficher les options d'un véhicule
                            break;
                        case 6:
                            AjouterOptionsVehiculeMenu(); // Ici j'appelle la méthode pour ajouter des options à un véhicule
                            break;
                        case 7:
                            SupprimerOptionsVehiculeMenu(); // Ici j'appelle la méthode pour supprimer des options d'un véhicule
                            break;
                        case 8:
                            AfficherOptionsGarageMenu(); // Ici j'appelle la méthode pour afficher toutes les options du garage
                            break;
                        case 9:
                            AfficherMarquesMenu(); // Ici j'appelle la méthode pour afficher les marques
                            break;
                        case 10:
                            AfficherTypesMoteursMenu(); // Ici j'appelle la méthode pour afficher les types de moteurs
                            break;
                        case 11:
                            ChargerGarageMenu(); // Ici j'appelle la méthode pour charger le garage
                            break;
                        case 12:
                            SauvegarderGarageMenu(); // Ici j'appelle la méthode pour sauvegarder le garage
                            break;
                        case 13:
                            continuer = false;
                            break;
                        
//en cas d'erreur lors de la saisie ou autre un case default 
                        default:
                            Console.WriteLine("Cette option n'est pas encore implémentée.");
                            break;
                    }

                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"Erreur : {ex.Message}");
                }
                catch (MenuException ex)
                {
                    Console.WriteLine($"Erreur : {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur inattendue : {ex.Message}");
                }
            }

            Console.WriteLine("Merci d'avoir utilisé le garage !");
        }

        // Méthode pour afficher les véhicules
        private void AfficherVehicules()
        {
            garage.AfficherVehicules();
        }
        
        // Méthode pour ajouter un véhicule via le menu
private void AjouterVehiculeMenu()
{
    Console.WriteLine("Quel type de véhicule voulez-vous ajouter ? (1=Voiture, 2=Camion, 3=Moto)");
    int type;
    try
    {
        type = int.Parse(Console.ReadLine());
    }
    catch
    {
        Console.WriteLine("Erreur : saisie invalide.");
        return;
    }

    Console.Write("Nom : ");
    string nom = Console.ReadLine();

    Console.Write("Prix : ");
    double prix = double.Parse(Console.ReadLine());

    Console.Write("Marque : ");
    string marque = Console.ReadLine();

    // Sélection du moteur (ici on prend le premier moteur disponible pour simplifier)
    Moteur moteur = garage.Moteurs.Count > 0 ? garage.Moteurs[0] : null;

    if (moteur == null)
    {
        Console.WriteLine("Aucun moteur disponible. Veuillez ajouter un moteur dans le garage d'abord.");
        return;
    }

    switch (type)
    {
        case 1: // Voiture
            Console.Write("Puissance fiscale : ");
            int puissanceFiscale = int.Parse(Console.ReadLine());

            Console.Write("Nombre de portes : ");
            int portes = int.Parse(Console.ReadLine());

            Console.Write("Nombre de sièges : ");
            int sieges = int.Parse(Console.ReadLine());

            Console.Write("Taille du coffre (m3) : ");
            double coffre = double.Parse(Console.ReadLine());

            Voiture voiture = new Voiture(nom, prix, marque, moteur, puissanceFiscale, portes, sieges, coffre);
            garage.AjouterVehicule(voiture);
            Console.WriteLine("Voiture ajoutée avec succès !");
            break;

        case 2: // Camion
            Console.Write("Nombre d'essieux : ");
            int essieux = int.Parse(Console.ReadLine());

            Console.Write("Poids de chargement : ");
            double poids = double.Parse(Console.ReadLine());

            Console.Write("Volume de chargement : ");
            double volume = double.Parse(Console.ReadLine());

            Camion camion = new Camion(nom, prix, marque, moteur, essieux, poids, volume);
            garage.AjouterVehicule(camion);
            Console.WriteLine("Camion ajouté avec succès !");
            break;

        case 3: // Moto
            Console.Write("Cylindrée : ");
            int cylindree = int.Parse(Console.ReadLine());

            Moto moto = new Moto(nom, prix, marque, moteur, cylindree);
            garage.AjouterVehicule(moto);
            Console.WriteLine("Moto ajoutée avec succès !");
            break;

        default:
            Console.WriteLine("Type de véhicule invalide.");
            break;
    }
}

// Méthode pour supprimer un véhicule via le menu
private void SupprimerVehiculeMenu()
{
    if (garage.Vehicules.Count == 0)
    {
        Console.WriteLine("Aucun véhicule dans le garage à supprimer.");
        return;
    }

    // Ici j'affiche tous les véhicules avec leur index
    Console.WriteLine("--- Véhicules disponibles ---");
    for (int i = 0; i < garage.Vehicules.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {garage.Vehicules[i].Nom} ({garage.Vehicules[i].Marque})");
    }

    Console.Write("Numéro du véhicule à supprimer : ");
    int index;
    try
    {
        index = int.Parse(Console.ReadLine()) - 1;
        if (index < 0 || index >= garage.Vehicules.Count)
        {
            Console.WriteLine("Numéro invalide.");
            return;
        }

        // Ici je supprime le véhicule choisi
        Vehicule vehiculeASupprimer = garage.Vehicules[index];
        garage.SupprimerVehicule(vehiculeASupprimer);
        Console.WriteLine($"Véhicule '{vehiculeASupprimer.Nom}' supprimé avec succès !");
    }
    catch
    {
        Console.WriteLine("Saisie invalide.");
    }
}

// Méthode pour sélectionner un véhicule via le menu
private void SelectionnerVehiculeMenu()
{
    if (garage.Vehicules.Count == 0)
    {
        Console.WriteLine("Aucun véhicule dans le garage.");
        return;
    }

    // Ici j'affiche tous les véhicules avec leur index
    Console.WriteLine("--- Véhicules disponibles ---");
    for (int i = 0; i < garage.Vehicules.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {garage.Vehicules[i].Nom} ({garage.Vehicules[i].Marque})");
    }

    Console.Write("Numéro du véhicule à sélectionner : ");
    int index;
    try
    {
        index = int.Parse(Console.ReadLine()) - 1;
        if (index < 0 || index >= garage.Vehicules.Count)
        {
            Console.WriteLine("Numéro invalide.");
            return;
        }

        Vehicule vehicule = garage.Vehicules[index];
        Console.WriteLine($"Véhicule sélectionné : {vehicule.Nom} ({vehicule.Marque})");
        // Ici on pourrait ajouter d'autres actions sur le véhicule sélectionné
    }
    catch
    {
        Console.WriteLine("Saisie invalide.");
    }
}


// Méthode pour afficher les options d'un véhicule via le menu
private void AfficherOptionsVehiculeMenu()
{
    if (garage.Vehicules.Count == 0)
    {
        Console.WriteLine("Aucun véhicule dans le garage.");
        return;
    }

    // Ici j'affiche tous les véhicules avec leur index
    Console.WriteLine("--- Véhicules disponibles ---");
    for (int i = 0; i < garage.Vehicules.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {garage.Vehicules[i].Nom} ({garage.Vehicules[i].Marque})");
    }

    Console.Write("Numéro du véhicule pour afficher ses options : ");
    int index;
    try
    {
        index = int.Parse(Console.ReadLine()) - 1;
        if (index < 0 || index >= garage.Vehicules.Count)
        {
            Console.WriteLine("Numéro invalide.");
            return;
        }

        Vehicule vehicule = garage.Vehicules[index];

        if (vehicule.Options.Count == 0)
        {
            Console.WriteLine("Ce véhicule n'a aucune option.");
        }
        else
        {
            Console.WriteLine($"--- Options du véhicule {vehicule.Nom} ---");
            foreach (var option in vehicule.Options)
            {
                option.AfficherInfos(); // j'affiche les informations de chaque option
            }
        }
    }
    catch
    {
        Console.WriteLine("Saisie invalide.");
    }
}

// Méthode pour ajouter des options à un véhicule via le menu
private void AjouterOptionsVehiculeMenu()
{
    if (garage.Vehicules.Count == 0)
    {
        Console.WriteLine("Aucun véhicule dans le garage.");
        return;
    }

    // Ici j'affiche tous les véhicules avec leur index
    Console.WriteLine("--- Véhicules disponibles ---");
    for (int i = 0; i < garage.Vehicules.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {garage.Vehicules[i].Nom} ({garage.Vehicules[i].Marque})");
    }

    Console.Write("Numéro du véhicule auquel ajouter une option : ");
    int indexVehicule;
    try
    {
        indexVehicule = int.Parse(Console.ReadLine()) - 1;
        if (indexVehicule < 0 || indexVehicule >= garage.Vehicules.Count)
        {
            Console.WriteLine("Numéro invalide.");
            return;
        }

        Vehicule vehicule = garage.Vehicules[indexVehicule];

        if (garage.Options.Count == 0)
        {
            Console.WriteLine("Aucune option disponible dans le garage.");
            return;
        }

        // Ici j'affiche toutes les options disponibles
        Console.WriteLine("--- Options disponibles ---");
        for (int i = 0; i < garage.Options.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {garage.Options[i].Nom} ({garage.Options[i].Prix} €)");
        }

        Console.Write("Numéro de l'option à ajouter : ");
        int indexOption = int.Parse(Console.ReadLine()) - 1;
        if (indexOption < 0 || indexOption >= garage.Options.Count)
        {
            Console.WriteLine("Numéro d'option invalide.");
            return;
        }

        Option optionAAjouter = garage.Options[indexOption];

        // Ici j'ajoute l'option au véhicule
        vehicule.AjouterOption(optionAAjouter);
        Console.WriteLine($"Option '{optionAAjouter.Nom}' ajoutée au véhicule '{vehicule.Nom}'.");
    }
    catch
    {
        Console.WriteLine("Saisie invalide.");
    }
}

// Méthode pour supprimer des options d'un véhicule via le menu
private void SupprimerOptionsVehiculeMenu()
{
    if (garage.Vehicules.Count == 0)
    {
        Console.WriteLine("Aucun véhicule dans le garage.");
        return;
    }

    // Ici j'affiche tous les véhicules avec leur index
    Console.WriteLine("--- Véhicules disponibles ---");
    for (int i = 0; i < garage.Vehicules.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {garage.Vehicules[i].Nom} ({garage.Vehicules[i].Marque})");
    }

    Console.Write("Numéro du véhicule pour supprimer une option : ");
    int indexVehicule;
    try
    {
        indexVehicule = int.Parse(Console.ReadLine()) - 1;
        if (indexVehicule < 0 || indexVehicule >= garage.Vehicules.Count)
        {
            Console.WriteLine("Numéro invalide.");
            return;
        }

        Vehicule vehicule = garage.Vehicules[indexVehicule];

        if (vehicule.Options.Count == 0)
        {
            Console.WriteLine("Ce véhicule n'a aucune option à supprimer.");
            return;
        }

        // Ici j'affiche les options du véhicule
        Console.WriteLine($"--- Options du véhicule {vehicule.Nom} ---");
        for (int i = 0; i < vehicule.Options.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {vehicule.Options[i].Nom} ({vehicule.Options[i].Prix} €)");
        }

        Console.Write("Numéro de l'option à supprimer : ");
        int indexOption = int.Parse(Console.ReadLine()) - 1;
        if (indexOption < 0 || indexOption >= vehicule.Options.Count)
        {
            Console.WriteLine("Numéro d'option invalide.");
            return;
        }

        Option optionASupprimer = vehicule.Options[indexOption];

        // Ici je supprime l'option du véhicule
        vehicule.Options.Remove(optionASupprimer);
        Console.WriteLine($"Option '{optionASupprimer.Nom}' supprimée du véhicule '{vehicule.Nom}'.");
    }
    catch
    {
        Console.WriteLine("Saisie invalide.");
    }
}

// Méthode pour afficher toutes les options disponibles dans le garage
private void AfficherOptionsGarageMenu()
{
    if (garage.Options.Count == 0)
    {
        Console.WriteLine("Aucune option disponible dans le garage.");
        return;
    }

    Console.WriteLine("--- Options disponibles dans le garage ---");
    foreach (var option in garage.Options)
    {
        option.AfficherInfos(); // Ici j'affiche les informations de chaque option
    }
}

// Méthode pour afficher toutes les marques des véhicules du garage
private void AfficherMarquesMenu()
{
    if (garage.Vehicules.Count == 0)
    {
        Console.WriteLine("Aucun véhicule dans le garage.");
        return;
    }

    Console.WriteLine("--- Marques des véhicules ---");

    // Ici je parcours les véhicules pour récupérer les marques
    HashSet<string> marques = new HashSet<string>();
    foreach (var vehicule in garage.Vehicules)
    {
        marques.Add(vehicule.Marque); // j'ajoute chaque marque dans un ensemble pour éviter les doublons
    }

    // Ici j'affiche toutes les marques
    foreach (var marque in marques)
    {
        Console.WriteLine(marque);
    }
}

// Méthode pour afficher tous les types de moteurs disponibles dans le garage
private void AfficherTypesMoteursMenu()
{
    if (garage.Moteurs.Count == 0)
    {
        Console.WriteLine("Aucun moteur disponible dans le garage.");
        return;
    }

    Console.WriteLine("--- Types de moteurs disponibles ---");

    // Ici je parcours les moteurs pour récupérer leurs types
    HashSet<string> types = new HashSet<string>();
    foreach (var moteur in garage.Moteurs)
    {
        types.Add(moteur.Type); // j'ajoute chaque type dans un ensemble pour éviter les doublons
    }

    // Ici j'affiche tous les types
    foreach (var type in types)
    {
        Console.WriteLine(type);
    }
}

// Méthode pour charger le garage depuis un fichier JSON via le menu
private void ChargerGarageMenu()
{
    Console.Write("Chemin du fichier à charger : ");
    string chemin = Console.ReadLine();

    try
    {
        Garage garageCharge = Garage.ChargerGarage(chemin);

        // Ici je remplace le garage actuel par le garage chargé
        this.garage = garageCharge;

        Console.WriteLine("Garage chargé avec succès !");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erreur lors du chargement : {ex.Message}");
    }
}

// Méthode pour sauvegarder le garage dans un fichier JSON via le menu
private void SauvegarderGarageMenu()
{
    Console.Write("Chemin du fichier pour sauvegarder le garage : ");
    string chemin = Console.ReadLine();

    try
    {
        // Ici j'appelle la méthode de Garage pour sauvegarder
        garage.SauvegarderGarage(chemin);
        Console.WriteLine("Garage sauvegardé avec succès !");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erreur lors de la sauvegarde : {ex.Message}");
    }
}










    }
}
