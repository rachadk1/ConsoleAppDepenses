
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Globalization;
using ConsoleAppDepenses.Models;
using ConsoleAppDepenses.Services;
using ConsoleAppDepenses.Persistence;

namespace ConsoleAppDepenses
{
    class Program
    {
        static void Main(string[] args)
        {

            Utilisateur utilisateur;
            GestionnaireDepenses gestionnaire = new GestionnaireDepenses();

            try
            {
                DonneesApplication? donnees = ChargerDonnees();

                if (donnees != null)
                {
                    utilisateur = donnees.Utilisateur;

                    gestionnaire.BudgetDepasse += utilisateur.RecevoirAlerteBudget;

                    gestionnaire.BudgetMaximal = donnees.Budget;
                    gestionnaire.ChargerDepenses(donnees.Depenses);

                    Console.WriteLine("Donnees chargees avec succes.");
                }
                else
                {
                    utilisateur = new Utilisateur(
                        "Rachad", "Kouakou", "rachad-k@ivoiremail.com"
                    );

                    gestionnaire.BudgetDepasse += utilisateur.RecevoirAlerteBudget;

                    // Depenses de demonstration du premier demarrage
                    gestionnaire.AjouterDepense(new Depense(
                        65.50, CategorieDepenses.Transport,
                        DateTime.Today, "Carburant"
                    ));

                    gestionnaire.AjouterDepense(new Depense(
                        120, CategorieDepenses.Alimentation,
                        DateTime.Today, "Courses"
                    ));

                    gestionnaire.AjouterDepense(new Depense(
                        850, CategorieDepenses.Logement,
                        DateTime.Today, "Loyer"
                    ));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur de chargement : " + ex.Message);
                return;
            }

            Console.WriteLine(
                $"Utilisateur : {utilisateur.Prenom} {utilisateur.Nom}"
            );



            while (true)
            {

                Console.WriteLine("\n===== GESTION DES DEPENSES =====");
                Console.WriteLine("1. Ajouter une depense");
                Console.WriteLine("2. Modifier une depense");
                Console.WriteLine("3. Supprimer une depense");
                Console.WriteLine("4. Lister les depenses");
                Console.WriteLine("5. Rechercher des depenses");
                Console.WriteLine("6. Filtrer les depenses");
                Console.WriteLine("7. Afficher le rapport general");
                Console.WriteLine("8. Definir le budget maximal");
                Console.WriteLine("9. Sauvegarder les donnees");
                Console.WriteLine("0. Quitter l'application");

                Console.Write("Choix : ");

                string? choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        {
                            Depense? depense = SaisirDepense();

                            if (depense != null)
                            {
                                gestionnaire.AjouterDepense(depense);
                                Console.WriteLine("Depense ajoutee avec succes.");
                            }
                            break;
                        }

                    case "2":
                        {
                            gestionnaire.AfficherDepenses();

                            Console.Write("Numero de la depense a modifier : ");

                            if (int.TryParse(Console.ReadLine(), out int numero))
                            {
                                Depense? nouvelleDepense = SaisirDepense();

                                if (nouvelleDepense != null)
                                {
                                    if (gestionnaire.ModifierDepense(
                                        numero, nouvelleDepense))
                                    {
                                        Console.WriteLine("Depense modifiee.");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Depense introuvable.");
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Numero invalide.");
                            }
                            break;
                        }

                    case "3":
                        {
                            gestionnaire.AfficherDepenses();

                            Console.Write("Numero de la depense a supprimer : ");

                            if (int.TryParse(Console.ReadLine(), out int numero))
                            {
                                if (gestionnaire.SupprimerDepense(numero))
                                {
                                    Console.WriteLine("Depense supprimee.");
                                }
                                else
                                {
                                    Console.WriteLine("Depense introuvable.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Numero invalide.");
                            }
                            break;
                        }

                    case "4":
                        gestionnaire.AfficherDepenses();
                        break;



                    case "5":
                        {
                            Console.Write("Mot cle a rechercher : ");
                            string motCle = Console.ReadLine() ?? "";

                            List<Depense> resultats =
                                gestionnaire.RechercherDepenses(motCle);

                            AfficherResultats(resultats);
                            break;
                        }

                    case "6":
                        MenuFiltrage(gestionnaire);
                        break;

                    case "7":
                        gestionnaire.AfficherRapport(utilisateur, Console.WriteLine);
                        break;

                    case "8":
                        {
                            Console.WriteLine(
                                $"Budget actuel : {gestionnaire.BudgetMaximal:F2} $"
                            );

                            Console.Write("Nouveau budget maximal : ");

                            if (double.TryParse(Console.ReadLine(), out double budget)
                                && budget > 0 && double.IsFinite(budget))
                            {
                                gestionnaire.BudgetMaximal = budget;

                                Console.WriteLine("Budget modifie avec succes.");
                            }
                            else
                            {
                                Console.WriteLine("Budget invalide.");
                            }

                            break;
                        }

                    case "9":
                        SauvegarderDonnees(utilisateur, gestionnaire);
                        break;


                    case "0":
                        if (SauvegarderDonnees(utilisateur, gestionnaire))
                        {
                            Console.WriteLine("Au revoir !");
                            return;
                        }
                        break;

                    case null:
                        SauvegarderDonnees(utilisateur, gestionnaire);
                        return;


                    default:
                        Console.WriteLine("Choix invalide.");
                        break;
                }
            }

        }


        static void AfficherResultats(List<Depense> resultats)
        {
            if (resultats.Count == 0)
            {
                Console.WriteLine("Aucune depense trouvee.");
                return;
            }

            Console.WriteLine("\n===== RESULTATS =====");

            foreach (Depense d in resultats)
            {
                Console.WriteLine($"{d.Date:dd/MM/yyyy} | " +
                                  $"{d.Categorie} | {d.Montant:F2} $ | " +
                                  $"{d.Description}");
            }

            Console.WriteLine($"Nombre de resultats : {resultats.Count}");
        }


        static Depense? SaisirDepense()
        {
            Console.Write("Montant : ");

            if (!double.TryParse(Console.ReadLine(), out double montant)
                || montant <= 0 || !double.IsFinite(montant))
            {
                Console.WriteLine("Montant invalide.");
                return null;
            }

            Console.WriteLine("\nCategories :");
            Console.WriteLine("1. Alimentation");
            Console.WriteLine("2. Logement");
            Console.WriteLine("3. Transport");
            Console.WriteLine("4. Loisirs");
            Console.WriteLine("5. Autres");

            Console.Write("Choisir une categorie : ");

            if (!int.TryParse(Console.ReadLine(), out int choix)
                || choix < 1 || choix > 5)
            {
                Console.WriteLine("Categorie invalide.");
                return null;
            }

            CategorieDepenses categorie =
                (CategorieDepenses)(choix - 1);

            Console.Write("Date (jj/mm/aaaa) : ");

            if (!DateTime.TryParseExact(
                Console.ReadLine(), "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime date))
            {
                Console.WriteLine("Date invalide.");
                return null;
            }

            Console.Write("Description : ");
            string description = Console.ReadLine() ?? "";

            return new Depense(montant, categorie, date, description);
        }


        static void MenuFiltrage(GestionnaireDepenses gestionnaire)
        {
            Console.WriteLine("\n===== FILTRER LES DEPENSES =====");
            Console.WriteLine("1. Filtrer par categorie");
            Console.WriteLine("2. Filtrer par periode");
            Console.WriteLine("3. Filtrer par montant");
            Console.WriteLine("0. Retour au menu principal");

            Console.Write("Choix : ");
            string? choix = Console.ReadLine();

            switch (choix)
            {
                case "1":
                    {
                        Console.WriteLine("1. Alimentation");
                        Console.WriteLine("2. Logement");
                        Console.WriteLine("3. Transport");
                        Console.WriteLine("4. Loisirs");
                        Console.WriteLine("5. Autres");

                        Console.Write("Categorie : ");

                        if (int.TryParse(Console.ReadLine(), out int numero)
                            && numero >= 1 && numero <= 5)
                        {
                            CategorieDepenses categorie =
                                (CategorieDepenses)(numero - 1);

                            AfficherResultats(
                                gestionnaire.FiltrerParCategorie(categorie)
                            );
                        }
                        else
                        {
                            Console.WriteLine("Categorie invalide.");
                        }

                        break;
                    }

                case "2":
                    {
                        Console.Write("Date de debut (jj/mm/aaaa) : ");

                        bool debutValide = DateTime.TryParseExact(
                            Console.ReadLine(), "dd/MM/yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None, out DateTime debut
                        );

                        Console.Write("Date de fin (jj/mm/aaaa) : ");

                        bool finValide = DateTime.TryParseExact(
                            Console.ReadLine(), "dd/MM/yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None, out DateTime fin
                        );

                        if (debutValide && finValide && debut <= fin)
                        {
                            AfficherResultats(
                                gestionnaire.FiltrerParPeriode(debut, fin)
                            );
                        }
                        else
                        {
                            Console.WriteLine("Periode invalide.");
                        }

                        break;
                    }

                case "3":
                    {
                        Console.Write("Montant minimum : ");
                        bool minValide = double.TryParse(
                            Console.ReadLine(), out double minimum
                        );

                        Console.Write("Montant maximum : ");
                        bool maxValide = double.TryParse(
                            Console.ReadLine(), out double maximum
                        );

                        if (minValide && maxValide
                            && double.IsFinite(minimum)
                            && double.IsFinite(maximum)
                            && minimum >= 0 && maximum >= minimum)
                        {
                            AfficherResultats(
                                gestionnaire.FiltrerParMontant(minimum, maximum)
                            );
                        }
                        else
                        {
                            Console.WriteLine("Intervalle de montants invalide.");
                        }

                        break;
                    }

                case "0":
                    break;

                default:
                    Console.WriteLine("Choix invalide.");
                    break;
            }
        }


        static bool SauvegarderDonnees(Utilisateur utilisateur,GestionnaireDepenses gestionnaire)
        {
            try
            {
                DonneesApplication donneesApplication =
                    new DonneesApplication();

                donneesApplication.Utilisateur = utilisateur;
                donneesApplication.Budget = gestionnaire.BudgetMaximal;
                donneesApplication.Depenses =
                    gestionnaire.ObtenirToutesDepenses();

                string json = JsonSerializer.Serialize(
                    donneesApplication,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    }
                );

                File.WriteAllText("depenses.json", json);

                Console.WriteLine("Donnees sauvegardees avec succes.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur de sauvegarde : " + ex.Message);
                return false;
            }
        }


        static DonneesApplication? ChargerDonnees()
        {
            if (File.Exists("depenses.json"))
            {
                string contenu = File.ReadAllText("depenses.json");

                return JsonSerializer.Deserialize<DonneesApplication>(
                    contenu
                ) ?? throw new Exception("Fichier JSON invalide.");
            }

            return null;
        }


    }
}
