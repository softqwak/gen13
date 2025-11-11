using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gen13.Interfaces
{
    internal interface IFitnessFunction
    {
        double Evaluate(double[] genes);
    }
}
