using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using gen13.Interfaces;

namespace gen13.Fitness
{
    internal class MySimpleFitness : IFitnessFunction
    {
        public double Evaluate(double[] genes)
        {
            return genes.Sum();
        }
    }
}
