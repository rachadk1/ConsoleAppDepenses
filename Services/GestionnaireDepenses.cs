using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleAppDepenses.Models;

namespace ConsoleAppDepenses.Services
{
    public class GestionnaireDepenses
    {
        private List<Depense> depenses = new List<Depense>();

        public void AjouterDepense(Depense depense)
        {
            depenses.Add(depense);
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


    }
}
