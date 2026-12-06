using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Mathematics
{
    #region Enums
    public enum BayesProb
    {
        P_Of_A,  // Probability of A
        P_Of_AB, // Probability of A, given B
        P_Of_B,  // Probability of B
        P_Of_BA  // Probability of B, given A
    }
    #endregion

    public static class Statistics
    {
        #region Constants
        // The total possible number of int values
        public const int POSSIBLE_BYTE_VALUES = 256;
        #endregion

        #region Probabilites
        /// <summary>
        /// Calculate the entropy of
        ///  a probability distribution
        /// Input is assumed to be normalized
        /// </summary>
        public static double EntropyOfDistribution(double[] distribution, double? newBase)
        {
            double sum = 0;
            double dBase = (double)newBase;

            if (newBase != null)
                for (int i = 0; i < distribution.Length; i++)
                    sum += distribution[i] * Math.Log(distribution[i], dBase);
            else
                for (int i = 0; i < distribution.Length; i++)
                    sum += distribution[i] * Math.Log(distribution[i]);

            return -sum;
        }

        /// <summary>
        /// Normalize a probability distribution
        /// </summary>
        public static void NormalizeDistribution(double[] distro)
        {
            double sum = 0.0;

            for (int i = 0; i < distro.Length; i++)
                sum += distro[i];

            for (int i = 0; i < distro.Length; i++)
                distro[i] /= sum;

        }

        /// <summary>
        /// Bayes theorem
        ///  
        ///  P(A | B) = P(A and B) / P(B)
        ///            OR
        ///  P(A | B) = P(B | A)P(A) / P(B)
        ///  
        ///  P(A | B) is the conditional probability of
        ///  event A occurring, given that B is true.
        ///  
        ///  P(B | A) is the conditional probability of
        ///  event B occurring, given that A is true
        ///  
        ///  P(A) and P(B) are the probabilities of A and B
        ///  occurring independently of one another
        /// 
        ///  Specify which probability
        ///  to return. 
        ///  The arguments are parts
        ///  of the whole of possiblities
        ///  better known as the probability:
        ///   s: portion where A and B
        ///   t: portion where A and not B
        ///   u: portion where not A and B
        ///   v: portion where not A and not B
        /// </summary>
        public static double Bayes(double s, double t, double u, double v, BayesProb desiredOutput)
        {
            // s + t
            double o_1 = s + t;

            // s + u
            double o_3 = s + u;

            // s + t + u + v
            double o_5 = s + t + u + v;

            switch (desiredOutput)
            {
                case BayesProb.P_Of_A:
                    return o_1 / o_5;
                case BayesProb.P_Of_AB:
                    return s /o_3;
                case BayesProb.P_Of_B:
                    return o_3 / o_5;
                case BayesProb.P_Of_BA:
                    return s / o_1;
                default:
                    break;
            }

            return double.NaN;
        }

        /// <summary>
        /// Convert a list of byte arrays
        ///  to an array of probability distributions
        /// The output double array contains the prob.
        ///  of finding the byte value of the index in
        ///  the source sample data set
        /// All byte arrays are assumed to be of
        ///  the same size
        /// Threshold index is assumed to be less
        ///  than or equal too the length of the
        ///  byte array
        /// </summary>
        public static double[] GetLocalizedProbDistributionOfDataDet(IList<byte[]> sampleData, int thresholdIndex)
        {
            // Check for empty input
            if (sampleData.Count == 0)
                throw new Exception("Sample data contains no entries");

            // The return distribution
            double[] res = new double[POSSIBLE_BYTE_VALUES];

            // The denominator for the upcoming
            //  calculation. This is the total
            //  number of times that a value can appear
            double possibleAppearances = thresholdIndex * sampleData.Count;

            // Loop over the sample data array
            for (int i = 0; i < sampleData.Count; i++)

                // Loop from the zeroth index to
                //  the threshold index
                for (int j = 0; j < thresholdIndex; j++)
                {
                    // Get the byte value as int
                    //  at the current position
                    int curValue = sampleData[i][j];

                    // Add one over the max number
                    //  of possible appearances
                    res[curValue] += 1.0 / possibleAppearances;
                }

            // Return the resulting array
            return res;
        }
        #endregion
    }
}
