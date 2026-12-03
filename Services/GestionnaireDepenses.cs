using ConsoleAppDepenses.Events;
using ConsoleAppDepenses.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppDepenses.Services
{
    public class GestionnaireDepenses
    {
        private List<Depense> depenses = new List<Depense>();

        private double budgetMaximal = 2000;

        public double BudgetMaximal
        {
            get
            {
                return budgetMaximal;
            }

            set
            {
                if (value <= 0 || !double.IsFinite(value))
                {
                    throw new ArgumentException(
                        "Le budget doit etre positif et fini."
                    );
                }

                budgetMaximal = value;
                VerifierBudget();
            }
        }

        public event EventHandler<BudgetDepasseEventArgs>? BudgetDepasse;




        public void AjouterDepense(Depense depense)
        {
            depenses.Add(depense);

            VerifierBudget();
        }



        public bool SupprimerDepense(int numero)
        {
            if (numero >= 1 && numero <= depenses.Count)
            {
                depenses.RemoveAt(numero - 1);
                return true;
            }

            return false;
        }



        public bool ModifierDepense(int numero, Depense nouvelleDepense)
        {
            if (numero >= 1 && numero <= depenses.Count)
            {
                depenses[numero - 1] = nouvelleDepense;

                VerifierBudget();

                return true;
            }

            return false;
        }



        public void AfficherDepenses()
        {
            if (depenses.Count == 0)
            {
                Console.WriteLine("Aucune dépense enregistrée.");
                return;
            }

            Console.WriteLine("\n===== LISTE DES DEPENSES =====");

            for (int i = 0; i < depenses.Count; i++)
            {
                Depense d = depenses[i];

                Console.WriteLine($"{i + 1}. {d.Date:dd/MM/yyyy} | " +
                                  $"{d.Categorie} | {d.Montant:F2} $ | " +
                                  $"{d.Description}");
            }
        }


        public List<Depense> RechercherDepenses(string motCle)
        {
            Predicate<Depense> recherche = d =>
                d.Description.Contains(
                    motCle, StringComparison.OrdinalIgnoreCase
                );

            return depenses.FindAll(recherche);
        }

        public List<Depense> FiltrerParCategorie(
        CategorieDepenses categorie)
        {
            Func<Depense, bool> filtre =
                d => d.Categorie == categorie;

            return depenses.Where(filtre).ToList();
        }

        public List<Depense> FiltrerParPeriode(
        DateTime debut, DateTime fin)
        {
            return depenses.Where(d =>
                d.Date.Date >= debut.Date &&
                d.Date.Date <= fin.Date
            ).ToList();
        }

        public List<Depense> FiltrerParMontant(
        double minimum, double maximum)
        {
            return depenses.Where(d =>
                d.Montant >= minimum &&
                d.Montant <= maximum
            ).ToList();
        }


        public double CalculerTotal()
        {
            return depenses.Sum(d => d.Montant);
        }

        public double CalculerMoyenne()
        {
            if (depenses.Count == 0)
            {
                return 0;
            }

            return depenses.Average(d => d.Montant);
        }

        public double CalculerMaximum()
        {
            if (depenses.Count == 0)
            {
                return 0;
            }

            return depenses.Max(d => d.Montant);
        }

        public int NombreDepenses()
        {
            return depenses.Count;
        }


        public Dictionary<CategorieDepenses, double> RepartitionParCategorie()
        {
            Dictionary<CategorieDepenses, double> repartition =
                new Dictionary<CategorieDepenses, double>();

            var groupes = depenses.GroupBy(d => d.Categorie);

            foreach (var groupe in groupes)
            {
                repartition.Add(
                    groupe.Key,
                    groupe.Sum(d => d.Montant)
                );
            }

            return repartition;
        }


        public void AfficherRapport(Utilisateur utilisateur,
                                    Action<string> afficher)
        {
            afficher("\n=========================================");
            afficher("          RAPPORT DES DEPENSES");
            afficher("=========================================");

            afficher($"Utilisateur : {utilisateur.Prenom} {utilisateur.Nom}");
            afficher($"Budget maximal : {BudgetMaximal:F2} $");
            afficher($"Nombre de depenses : {NombreDepenses()}");
            afficher($"Montant total : {CalculerTotal():F2} $");
            afficher($"Montant moyen : {CalculerMoyenne():F2} $");
            afficher($"Depense maximale : {CalculerMaximum():F2} $");

            afficher("\nRepartition par categorie");

            foreach (var categorie in RepartitionParCategorie())
            {
                afficher($"{categorie.Key} : {categorie.Value:F2} $");
            }

            afficher( $"\nBudget restant : {BudgetMaximal - CalculerTotal():F2} $");

            afficher("=========================================");
        }


        private void VerifierBudget()
        {
            double total = CalculerTotal();

            if (total > BudgetMaximal)
            {
                BudgetDepasse?.Invoke(
                    this,
                    new BudgetDepasseEventArgs(BudgetMaximal, total)
                );
            }
        }


        public List<Depense> ObtenirToutesDepenses()
        {
            return depenses.ToList();
        }


        public void ChargerDepenses(List<Depense> nouvellesDepenses)
        {
            depenses = nouvellesDepenses.ToList();

            VerifierBudget();
        }

    }
}
