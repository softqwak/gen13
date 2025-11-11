using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using gen13.Interfaces;

namespace gen13.Core
{
    internal class Population
    {

        public List<Individual> Individuals { get; set; }
        public int PopulationCount { get; set; }
        public int args { get; set; }

        public IFitnessFunction _fitness;
        private ICrossingoverOperator _crossingover;
        public IMutationOperator _mutation;

        public Population(
            int populationCount,
            int argsCount,
            IFitnessFunction fitness,
            ICrossingoverOperator crossingover,
            IMutationOperator mutation
        )
        {
            _fitness = fitness;
            _crossingover = crossingover;
            _mutation = mutation;
            PopulationCount = populationCount;
            args = argsCount;
            Individuals = new List<Individual>();
        }

        public void NewIndividual(List<bool> dna)
        {
            Individual individual = new Individual(dna, _fitness, _mutation);
            Individuals.Add(individual);
        }

        public void SortByDec()
        {
            var a = Individuals
                .Select(ind => ind)
                .OrderByDescending(ind => ind.Fitness)
                .ToList();
            Individuals = a;
        }

        public void Show()
        {
            foreach (Individual i in Individuals)
                Console.WriteLine(
                    $"[" +
                    $"{string.Join("][", i.chromosome.genes.Select(g => $"{Math.Round(g.GetValue(), 6),15}"))}]" +
                    $"{{{Math.Round(i.Fitness, 6),15}}}"
                );
        }

        public List<Individual> SelectPair()
        {
            return Individuals;
        }

        public void Clean()
        {

        }
    }
}
