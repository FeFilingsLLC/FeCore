using Fe.Core;
using Fe.Core.ClassFactory;
using Fe.Core.Interfaces;
using Fe.Data.Interfaces;
using Fe.MachineLearning.Genetics;
using Fe.MachineLearning.Interfaces.Actors;
using Fe.MachineLearning.Interfaces.Genetics;
using System;

namespace Fe.MachineLearning
{
    public static class Factory
    {
        #region Members
        private static IDataSource _dataSource;
        #endregion

        #region Properties
        private static IDataSource DataSource
        {
            get
            {
                if (!TryGetDataSource())
                    throw new Exception("No data source available");

                return _dataSource;
            }
        }
        #endregion

        #region Methods
        /// <summary>
        /// Attempt to build a gen
        ///  alg manager
        /// </summary>
        public static bool TryBuildGenAlgManager(IEvaluator evaluator, IActor actor, out IGenAlgManager output)
        {
            // Initialize output
            output = null;

            // Attempt to create a manager
            try
            {
                // Get pop size from data source
                if (!DataSource.TryGetDataObject(typeof(IEnvironmentalSetting), EnvironmentalSettingIDs.GEN_ALG_POP_SIZE, out IDataObject envSettPopSize))
                    throw new Exception("No population size setting configured");

                int popSize = (int)((IEnvironmentalSetting)envSettPopSize.DataValue).Value;

                output = new GenAlgManager(actor, evaluator, popSize);
            }
            catch (Exception exc)
            {
                Logging.Error($"Failure to build manager: {exc.Message}\n{exc.StackTrace}");

                return false;
            }

            return true;
        }

        #region Private
        /// <summary>
        /// Grab the data source
        ///  via dependency injection
        /// </summary>
        /// <returns></returns>
        private static bool TryGetDataSource()
        {
            // No need to get it
            if (_dataSource != null)
                return true;

            try
            {
                // Get implementation from the
                //  class registry
                _dataSource = ClassRegistry.GetImpl<IDataSource>();

                // Return false if it failed
                //  to initialize
                if (_dataSource == null)
                    return false;
            }
            catch (Exception exc)
            {
                Logging.Error($"Error getting data source: {exc.Message}\n{exc.StackTrace}");

                return false;
            }

            return true;
        }
        #endregion

        #endregion
    }
}
