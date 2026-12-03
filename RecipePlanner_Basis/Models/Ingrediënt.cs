using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipePlanner_Basis.Models
{
    public class Ingrediënt
    {
        public string Naam { get; set; } = string.Empty;
        public string Hoeveelheid { get; set; } = string.Empty;
        public string Eenheid { get; set; } = string.Empty;

        public override string ToString() =>
            string.IsNullOrWhiteSpace(Hoeveelheid)
                ? Naam
                : $"{Hoeveelheid} {Eenheid} {Naam}".Trim();

    }
}
