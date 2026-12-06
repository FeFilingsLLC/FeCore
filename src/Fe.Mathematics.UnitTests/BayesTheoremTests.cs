using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SB.Mathematics.UnitTests
{
    public class BayesTheoremTests
    {
        /* 
         * Three urns contain 6 red, 4 black;
         *  4 red, 6 black, and 5 red, 5 black balls respectively.
         *  One of the urns is selected at random and a ball is
         *  drawn from it. If the ball drawn is red, find the
         *  probability that it is drawn from the first urn.
         *  
         *  Solution: Let E1, E2, E3, and A be the events defined as follows:
         *            E1 = urn first is chosen 
         *            E2 = urn second is chosen
         *            E3 = urn third is chosen 
         *            A = ball drawn is red
         *  
         *  Since there are three urns and one of the three urns 
         *  is chosen at random, therefore:
         *  P(E1) = P(E2) = P(E3) = 1/3
         *  
         *  If E1 has already occurred, then urn first has been chosen,
         *  containing 6 red and 4 black balls. The probability of
         *  drawing a red ball from it is 6/10.
         *  
         *  So, P(A/E1) = 6/10
         *  
         *  Similarly, you have P(A/E2) = 4/10 and P(A/E3) = 5/10
         *  
         *  You are required to find the P(E1/A) i.e., given that the
         *  ball drawn is red, what is the probability that it
         *  is drawn from the first urn.
         *  
         *  By Bayes theorem, you have
         *  
         *  P(E1/A) = P(E1) P(A/E1)P(E1) P(A/E1) + P(E2) P(A/E2) + P(E3) P(A/E3)
         *  = 1/3 * 6/10(1/3 * 6/10) + (1/3 * 4/10) + (1/3 * 5/10)
         *  = 2/5
         *  
         */
        [Fact]
        public void BayesTheoremWorks()
        {
            int s = 6;
            int t = 9;
            int u = 4;
            int v = 11;

            double pOfA = Statistics.Bayes(s, t, u, v, BayesProb.P_Of_A);
            double pOfB = Statistics.Bayes(s, t, u, v, BayesProb.P_Of_B);
            double pOfAgB = Statistics.Bayes(s, t, u, v, BayesProb.P_Of_AB);
            double pOfBgA = Statistics.Bayes(s, t, u, v, BayesProb.P_Of_BA);

            Assert.Equal(2.0 / 5.0, pOfBgA, .01);
        }
    }
}
