using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Utilities
{
    public static class RNG
    {
        #region Members
        private static Random _rng = new Random();
        #endregion

        #region Properties
        public static decimal NextDecimal
        {
            get
            {
                return (decimal)_rng.NextDouble();
            }
        }
        public static double NextDouble => _rng.NextDouble();
        public static int NextInt => _rng.Next();
        public static bool Coinflip => _rng.Next(2) == 0;
        #endregion

        #region Methods
        public static bool RandChance(double probability) => _rng.NextDouble() < probability;
        public static void ReSeed(int seed) => _rng = new Random(seed);
        public static double Uniform(double min, double max)
        {
            return min + (max - min) * _rng.NextDouble();
        }
        public static decimal Uniform(decimal min, decimal max)
        {
            return min + (max - min) * (decimal)_rng.NextDouble();
        }
        public static int Uniform(int min, int max)
        {
            return (int)(min + ((max - min) * _rng.NextDouble()));
        }

        public static void NextBytes(byte[] buffer)
        {
            _rng.NextBytes(buffer);
        }

        public static double[] Jitter(double[] d, double temperature, double min, double max, bool smooth = false)
        {
            double[] res = new double[d.Length];

            if (smooth)
            {
                for (uint i = 0; i < d.Length; i++)
                {
                    res[i] = d[i];
                    res[i] += Uniform(min, max) * temperature;
                }
            }
            else
            {
                for (uint i = 0; i < d.Length; i++)
                    if (RandChance(temperature))
                    {
                        res[i] = d[i];
                        res[i] += Uniform(min, max);
                    }
            }

            return res;
        }

        public static byte[] Jitter(byte[] b, double temperature, bool smooth = false)
        {
            byte[] res = new byte[b.Length];

            if (smooth)
            {
                for (uint i = 0; i < b.Length; i++)
                {
                    res[i] = b[i];
                    res[i] += (byte)((Uniform(-256.0, 256.0) * temperature) % 256);
                }
            }
            else
            {
                for (uint i = 0; i < b.Length; i++)
                    if (RandChance(temperature))
                    {
                        res[i] = b[i];
                        res[i] += (byte)(Uniform(-256.0, 256.0) % 256);
                    }
            }

            return res;
        }

        public static byte[] Mix(byte[] left, byte[] right, double temperature, bool smooth = false)
        {
            byte[] res = new byte[left.Length];

            if (smooth)
            {
                for (uint i = 0; i < left.Length; i++)
                {
                    if (Coinflip)
                        res[i] = left[i];
                    else
                        res[i] = right[i];

                    res[i] += (byte)((Uniform(-256.0, 256.0) * temperature) % 256);
                }
            }
            else
            {
                for (uint i = 0; i < left.Length; i++)
                {
                    if (Coinflip)
                        res[i] = left[i];
                    else
                        res[i] = right[i];

                    if (RandChance(temperature))
                        res[i] += (byte)((Uniform(-256.0, 256.0) * temperature) % 256);
                }
            }

            return res;
        }

        public static double[] Mix(double[] left, double[] right, double temperature, double min, double max, bool smooth = false)
        {
            double[] res = new double[left.Length];
            if (smooth)
            {
                for (uint i = 0; i < left.Length; i++)
                {
                    if (Coinflip)
                        res[i] = left[i];
                    else
                        res[i] = right[i];

                    if (RandChance(temperature))
                        res[i] += Uniform(min, max) * temperature;
                }
            }
            else
            {
                for (uint i = 0; i < left.Length; i++)
                {
                    if (RandChance(temperature))
                        res[i] = left[i];
                    else
                        res[i] = right[i];

                    res[i] += Uniform(min, max) * temperature;
                }
            }

            return res;
        }
        #endregion
    }
}
