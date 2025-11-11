using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using gen13.Utils;

namespace gen13.Core
{
    internal class Chromosome
    {

        public List<Gene> genes;
        List<bool> Exons { get; set; }


        public Chromosome(List<bool> dna)
        {
            Exons = dna;
            genes = new List<Gene>();
            foreach (double value in BitCodec.Decode(dna))
            {
                genes.Add(new Gene(value));
            }
        }

        public List<bool> GetExons()
        {
            return Exons;
        }
    }
}
