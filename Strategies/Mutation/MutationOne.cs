using gen13.Core;
using gen13.Interfaces;
using gen13.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gen13.Strategies.Mutation
{
    internal class MutationOne : IMutationOperator
    {
        Random rand = new();
        public void Mutate(List<Gene> genes)
        {
            double mutationRate = 0.05;
            double mutationPower = 5.0;
            foreach (var gene in genes)
            {
                if (rand.NextDouble() < mutationRate)
                {
                    var tmpgene = gene.GetValue() + (rand.NextDouble() - 0.5) * 2 * mutationPower;
                    tmpgene = Math.Clamp(tmpgene, BitCodec.GetMin(), BitCodec.GetMax());
                    gene.SetValue(tmpgene);
                }
            }
        }
    }
}
