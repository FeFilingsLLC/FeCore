using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Mathematics
{
    public static class Utility
    {
        /*
         * Seed for random number
         *  generator in debug
         */
#if DEBUG
        static int RNG_SEED = 32;
#else
        static int RNG_SEED = (int)DateTime.Now.Ticks;
#endif

        #region Properties
        public static Random RNG { get; } = new Random(RNG_SEED);
        #endregion

        #region Methods
        /// <summary>
        /// Generate a uniform double between
        ///  the given bounds
        /// </summary>
        public static double Uniform(double lowerBound, double upperBound)
        {
            // Get the range
            double range = upperBound - lowerBound;

            // Get a random double
            //  between 0 and 1
            double rand = RNG.NextDouble();

            // Scale the random double
            //  and shift up by the
            //  lower bound
            return (range * rand) + lowerBound;
        }

        /// <summary>
        /// Generate a uniform int
        ///  between the given bounds
        /// </summary>
        public static int Uniform(int lowerBound, int upperBound)
        {
            // Get the range
            int range = upperBound - lowerBound;

            // Get a random decimal
            //  between 0 and 1
            double rand = ((double)RNG.Next() / (double)int.MaxValue);

            // Scale the random double
            //  and shift up by the
            //  lower bound
            return ((int)(range * rand)) + lowerBound;
        }

        public static bool IsRightSmaller(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
                throw new ArgumentException("Byte arrays must be of equal length");

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] < b[i])
                    return true;
                else if (a[i] > b[i])
                    return false;
            }
            return false;
        }
        #endregion
    }
}
