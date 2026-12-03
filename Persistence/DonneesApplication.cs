using ConsoleAppDepenses.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppDepenses.Persistence
{
    public class DonneesApplication
    {
        public Utilisateur Utilisateur { get; set; } = new Utilisateur();

        public double Budget { get; set; } = 2000;

        public List<Depense> Depenses { get; set; } = new List<Depense>();
    }
}