using gen13.Core;
using gen13.Utils;
using gen13.Interfaces;

namespace gen13.Strategies.Mutation
{
    internal class MutationTwo : IMutationOperator
    {
        Random rand = new();
        public void Mutate(List<Gene> genes)
        {
            double mutationRate = 0.05;
            double baseMutationPower = 5.0;

            foreach (var gene in genes)
            {
                if (rand.NextDouble() < mutationRate)
                {
                    double value = gene.GetValue();
                    double min = BitCodec.GetMin();
                    double max = BitCodec.GetMax();
                    double range = max - min;

                    double distanceToEdge = Math.Min(value - min, max - value);
                    double factor = 1.0 - (distanceToEdge / (range / 2.0)); // ближе к краю → factor ближе к 1
                    factor = Math.Clamp(factor, 0.0, 1.5); // защита от выхода за пределы

                    double delta = (rand.NextDouble() - 0.5) * 2 * baseMutationPower * (1 + factor);

                    double tmpgene = value + delta;
                    tmpgene = Math.Clamp(tmpgene, min, max);

                    gene.SetValue(tmpgene);
                }
            }
        }
    }
}
