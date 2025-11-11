using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using gen13.Interfaces;

namespace gen13.Core
{
    internal class Individual
    {

        public Chromosome chromosome { get; set; }

        private IFitnessFunction _fitness;
        private IMutationOperator _mutation;
        public double Fitness { get; set; }

        public Individual(List<bool> dna, IFitnessFunction fitness, IMutationOperator mutation)
        {
            _fitness = fitness;
            _mutation = mutation;
            chromosome = new Chromosome(dna);
            Evaluate();
        }

        public void SetChromosome(List<bool> dna)
        {

        }

        public double Evaluate()
        {
            Fitness = _fitness.Evaluate(chromosome.genes.Select(g => g.GetValue()).ToArray());
            return 0;
        }

        public void Mutation()
        {
            _mutation.Mutate(chromosome.genes);
            Evaluate();
        }

        public List<bool> GetExons()
        {
            return new List<bool>();
        }
    }
}
