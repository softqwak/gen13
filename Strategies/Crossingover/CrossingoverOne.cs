using gen13.Core;
using gen13.Interfaces;
using gen13.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gen13.Strategies.Crossingover
{
    internal class CrossingoverOne : ICrossingoverOperator
    {
        static Random rand = new();
        public List<Individual> Execute(Population population)
        {
            int populationCount = population.Individuals.Count;
            int args = population.args;
            List<Individual> children = new List<Individual>();
            while (populationCount + children.Count < population.PopulationCount)
            {
                int idx1 = rand.Next(populationCount);
                int idx2;
                do
                {
                    idx2 = rand.Next(populationCount);
                } while (idx2 == idx1);

                var parent1 = population.Individuals[idx1].chromosome.genes;
                var parent2 = population.Individuals[idx2].chromosome.genes;
                double[] genes = new double[args];
                int crossPoint = rand.Next(1, args - 1);
                //Console.WriteLine($"tr {crossPoint}");
                for (int j = 0; j < args; j++)
                {
                    genes[j] = j < crossPoint ? parent1[j].GetValue() : parent2[j].GetValue();
                }
                Individual child = new Individual(BitCodec.Encode(genes), population._fitness, population._mutation);
                children.Add(child);
            }

            return children;
        }
    }
}
