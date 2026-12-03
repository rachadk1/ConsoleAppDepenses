using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppDepenses.Models
{
    public class Depense
    {
        private double montant;

        public double Montant
        {
            get { return montant; }

            set
            {
                if (value <= 0 || double.IsNaN(value) || double.IsInfinity(value))
                {
                    throw new ArgumentException("Le montant doit être positif et fini.");
                }

                montant = value;
            }
        }

        public CategorieDepenses Categorie { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; } = "";

        public Depense()
        {
        }

        public Depense(double montant, CategorieDepenses categorie,
                       DateTime date, string description)
        {
            Montant = montant;
            Categorie = categorie;
            Date = date;
            Description = description;
        }
    }
}