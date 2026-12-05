using System;

namespace Fe.Mathematics
{
    public class EnergyFlux
    {
        /// <summary>
        /// Computes the energy flux through a point in space.
        /// </summary>
        /// <param name="workEnergy">Energy costs of doing work.</param>
        /// <param name="transmissionEnergy">Energy cost of transmitting the energy.</param>
        /// <param name="decayEnergy">Cost of decay.</param>
        /// <param name="timeSpaceEnergy">Energy cost over time and space.</param>
        /// <returns>Calculated energy flux.</returns>
        public double ComputeFlux(double workEnergy,
                                  double transmissionEnergy,
                                  double decayEnergy,
                                  double timeSpaceEnergy,
                                  double workCostFactor,
                                  double transmissionCostFactor,
                                  double decayCostFactor,
                                  double timeSpaceCostFactor)
        {
            double flux = 0;

            flux += workCostFactor * workEnergy;
            flux += transmissionCostFactor * transmissionEnergy;
            flux += decayCostFactor * decayEnergy;
            flux += timeSpaceCostFactor * timeSpaceEnergy;

            return flux;
        }
    }
}
