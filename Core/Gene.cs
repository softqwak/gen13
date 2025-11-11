using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using gen13.Utils;

namespace gen13.Core
{
    internal class Gene
    {

        private double Value { get; set; }
        private List<bool> Exons { get; set; }

        public Gene(double gene)
        {
            Value = gene;
            Exons = BitCodec.EncodeOne(gene);
        }

        public void SetValue(double value)
        {
            Value = value;
        }

        public void SetExons(List<bool> exons)
        {
            Exons = exons;
        }

        public double GetValue()
        {
            return Value;
        }

        public List<bool> GetExons()
        {
            return Exons;
        }

        public void Mutation() { }
    }
}
