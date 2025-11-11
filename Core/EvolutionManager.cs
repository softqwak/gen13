using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using gen13.Interfaces;
using gen13.Utils;

namespace gen13.Core
{
    internal class EvolutionManager
    {

        public List<Population> populations { get; set; }
        int PopulationCount { get; set; }
        int GenerationCount { get; set; }
        public Random rand { get; set; }
        int N { get; set; }

        private IFitnessFunction _fitness;
        private ICrossingoverOperator _crossingover;
        private ISelectionOperator _selection;
        private IMutationOperator _mutation;

        public EvolutionManager(
            double min, double max, int argsCount,
            IFitnessFunction fitness,
            ICrossingoverOperator crossingover,
            ISelectionOperator selection,
            IMutationOperator mutation
        )
        {
            BitCodec.Init(min, max, 64);
            N = argsCount;
            rand = new Random();
            populations = new List<Population>();
            _fitness = fitness;
            _crossingover = crossingover;
            _selection = selection;
            _mutation = mutation;
        }

        public void InitPopulation(int populationCount, int generationCount)
        {
            Console.WriteLine($"инициализация первой популяции");
            PopulationCount = populationCount;
            GenerationCount = generationCount;
            Population population = new(populationCount, N, _fitness, _crossingover, _mutation);
            for (int i = 0; i < PopulationCount; i++)
            {
                List<double> gens = new List<double>();
                for (int j = 0; j < N; j++)
                    gens.Add(BitCodec.RandDouble());
                population.NewIndividual(BitCodec.Encode(gens));
            }
            population.SortByDec();
            population.Show();
            populations.Add(population);
        }

        public void Run(int count = 1)
        {
            Console.WriteLine(
                $"запуск эволюции. {GenerationCount} поколени{(GenerationCount < 5 ? "я" : "й")} {PopulationCount} индивид{(PopulationCount > 4 ? "ов" : PopulationCount > 1 ? "а" : null)}");
            for (int i = 0; i < GenerationCount; i++)
            {
                Console.WriteLine($"поколение {i + 1}");
                CreateNewGeneration();
                //Environment.Exit(0);
            }
            populations[0].Show();
        }

        public void CreateNewGeneration()
        {
            Population population = populations[0];
            // создание чистого поколения
            Population newPopulation = new(PopulationCount, N, _fitness, _crossingover, _mutation);
            // селекция
            List<Individual> parents = _selection.Execute(population);
            newPopulation.Individuals.AddRange(parents);
            // скрещивание
            List<Individual> children = _crossingover.Execute(newPopulation);
            newPopulation.Individuals.AddRange(children);            
            // мутация
            foreach(var ind in newPopulation.Individuals)
                ind.Mutation();
            // сортировка
            newPopulation.SortByDec();
            //newPopulation.Show();
            populations.Add(newPopulation);
            // удаление старого поколение
            RemovePopulation();
        }
        public void RemovePopulation(int index = 0)
        {
            populations.RemoveAt(index);
        }

        public void Test(int count = 1)
        {
            Console.WriteLine(
                $"запуск теста эффективности. {count} итераци{(count == 1 ? 'я' : count < 5 ? 'и' : 'й')}"
            );
        }

    }
}
