using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gen13.Utils
{
    internal class BitCodec
    {
        static double Min { get; set; }
        static double Max { get; set; }
        static int BitCount { get; set; }
        static int DigitsRound { get; set; }
        static Random rand { get; set; }

        static public void Init(double min, double max, int bitCount, int digitsRound = 6)
        {
            if (bitCount <= 0 || bitCount > 64)
                throw new ArgumentOutOfRangeException(nameof(bitCount), "bitCount must be 1..64 for this implementation.");

            Min = min;
            Max = max;
            BitCount = bitCount;
            DigitsRound = digitsRound;
            rand = new Random();
        }

        public static List<bool> EncodeOne(double value)
        {
            double ratio = (value - Min) / (Max - Min);
            ratio = Math.Clamp(ratio, 0.0, 1.0);

            ulong maxInt = BitCount == 64 ? ulong.MaxValue : (1UL << BitCount) - 1UL;
            ulong intValue = (ulong)Math.Round(ratio * maxInt);

            var bits = new List<bool>(BitCount);
            for (int i = BitCount - 1; i >= 0; i--)
                bits.Add((intValue >> i & 1UL) == 1UL);

            return bits;
        }

        public static List<bool> Encode(IEnumerable<double> values)
        {
            var bits = new List<bool>();
            foreach (var v in values)
                bits.AddRange(EncodeOne(v));
            return bits;
        }

        public static double DecodeOne(List<bool> bits)
        {
            if (bits.Count != BitCount)
                throw new ArgumentException($"bits.Count must equal BitCount ({BitCount})");

            ulong intValue = 0UL;
            foreach (var b in bits)
                intValue = intValue << 1 | (b ? 1UL : 0UL);

            ulong maxInt = BitCount == 64 ? ulong.MaxValue : (1UL << BitCount) - 1UL;

            double ratio = intValue / (double)maxInt;
            double result = Min + (Max - Min) * ratio;

            return Math.Round(result, DigitsRound);
        }

        public static List<double> Decode(List<bool> allBits)
        {
            if (allBits.Count % BitCount != 0)
                throw new ArgumentException("Total number of bits must be a multiple of BitCount");

            var result = new List<double>();
            for (int i = 0; i < allBits.Count; i += BitCount)
            {
                var slice = allBits.GetRange(i, BitCount);
                result.Add(DecodeOne(slice));
            }
            return result;
        }

        static public double RandDouble()
        {
            return GetMin() + rand.NextDouble() * (GetMax() - GetMin());
        }

        static public double GetMin() { return Min; }
        static public double GetMax() { return Max; }
    }
}
