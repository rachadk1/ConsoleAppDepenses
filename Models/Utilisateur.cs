using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleAppDepenses.Events;


namespace ConsoleAppDepenses.Models

{
    public class Utilisateur
    {
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public string Email { get; set; } = "";

        public Utilisateur()
        {
        }

        public Utilisateur(string nom, string prenom, string email)
        {
            Nom = nom;
            Prenom = prenom;
            Email = email;
        }


        public void RecevoirAlerteBudget(
            object? sender, BudgetDepasseEventArgs e)
        {
            Console.WriteLine("\n=========================================");

            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("ATTENTION !");
            Console.WriteLine(
                $"Le budget maximal de {e.BudgetMaximal:F2} $ a ete depasse."
            );
            Console.WriteLine(
                $"Total des depenses : {e.TotalDepenses:F2} $"
            );
            Console.WriteLine(
                $"Depassement : {e.MontantDepassement:F2} $"
            );

            Console.ResetColor();

            Console.WriteLine("=========================================");
        }

    }
}
