using gen13.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gen13.Interfaces
{
    internal interface ICrossingoverOperator
    {
        List<Individual> Execute(Population parents);
    }
}
