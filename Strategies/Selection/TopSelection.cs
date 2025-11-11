using gen13.Core;
using gen13.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gen13.Strategies.Selection
{
    internal class TopSelection : ISelectionOperator
    {
        public List<Individual> Execute(Population population)
        {
            List<Individual> top = new List<Individual>();
            List<Individual> individuals = population.Individuals;
            for (int i  = 0; i < individuals.Count / 2; i++)
            {
                top.Add(individuals[i]);
            }
            return top;
        }
    }
}
