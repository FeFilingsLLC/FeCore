using Fe.Core;
using Fe.MachineLearning.Interfaces.Genetics;
using Fe.Attributes;
using System;

namespace Fe.MachineLearning.Genetics
{
    public abstract class GeneticBase : AttributeMapBase, IGenetic
    {
        #region Properties
        /// <summary>
        /// Get the seed for this
        ///  genetic object
        /// </summary>
        public string Seed
        {
            get
            {
                try
                {
                    return _getSeed();
                }
                catch (Exception exc)
                {
                    Logging.Error($"Failure to get seed: {exc.Message}\n{exc.StackTrace}");
                }

                return string.Empty;
            }
        }
        #endregion

        #region Methods
        /// <summary>
        /// Clone this instanct and
        ///  perform a scalar mutation
        /// </summary>
        public bool TryCloneAndMutate(double rate, out IGenetic output)
        {
            // Initialize to null
            output = null;

            // Call abstract method
            try
            {
                output = _cloneAndMutate(rate);
            }
            catch (Exception exc)
            {
                Logging.Error($"Failure to perform crossover mutation: {exc.Message}\n{exc.StackTrace}");

                return false;
            }

            return true;
        }

        /// <summary>
        /// Perform crossover mutation
        /// </summary>
        public bool TryCrossoverMutation(IGenetic genetic, double rate, out IGenetic output)
        {
            // Initialize to null
            output = null;

            // Call abstract method
            try
            {
                output = _crossoverMutation(genetic, rate);
            }
            catch (Exception exc)
            {
                Logging.Error($"Failure to perform crossover mutation: {exc.Message}\n{exc.StackTrace}");

                return false;
            }

            return true;
        }
        #endregion

        #region Abstract
        protected abstract IGenetic _cloneAndMutate(double rate);
        protected abstract IGenetic _crossoverMutation(IGenetic genetic, double rate);
        protected abstract string _getSeed();
        #endregion
    }
}
