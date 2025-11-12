using gen13.Core;
using gen13.Fitness;
using gen13.Strategies;
using gen13.Strategies.Crossingover;
using gen13.Strategies.Mutation;
using gen13.Strategies.Selection;

namespace gen13
{
    internal class Program
    {
        

        static void Main(string[] args)
        {
            double minValue = 10;
            double maxValue = 100;
            int argsCount = 6;
            int populationCount = 200;
            int generationCount = 250;
            int runs = 2;


            EvolutionManager evolution = new(
                minValue, maxValue, argsCount,
                fitness: new MySimpleFitness(),
                crossingover: new CrossingoverOne(),
                selection: new TopSelection(),
                mutation: new MutationTwo()
            );
            evolution.InitPopulation(populationCount, generationCount);
            evolution.Run(runs);
        }
    }
}
