using gen13.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gen13.Interfaces
{
    internal interface IMutationOperator
    {
        void Mutate(List<Gene> genes);
    }
}
