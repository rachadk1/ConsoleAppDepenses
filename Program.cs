
using System;
using System.Globalization;
using ConsoleAppDepenses.Models;
using ConsoleAppDepenses.Services;

namespace ConsoleAppDepenses
{
    class Program
    {
        static void Main(string[] args)
        {
            Utilisateur utilisateur = new Utilisateur(
                "Rachad", "Kouakou", "rachad-k@youpmail.com"
            );

            GestionnaireDepenses gestionnaire =
                new GestionnaireDepenses();

            // Dépenses de démonstration
            gestionnaire.AjouterDepense(new Depense(
                65.50, CategorieDepenses.Transport,
                DateTime.Today, "Carburant"
            ));

            gestionnaire.AjouterDepense(new Depense(
                250, CategorieDepenses.Alimentation,
                DateTime.Today, "Courses"
            ));

            gestionnaire.AjouterDepense(new Depense(
                850, CategorieDepenses.Logement,
                DateTime.Today, "Loyer"
            ));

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
                Console.WriteLine("5. Quitter l'application");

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
                    case null:
                        Console.WriteLine("Au revoir !");
                        return;

                    default:
                        Console.WriteLine("Choix invalide.");
                        break;
                }
            }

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


    }
}
