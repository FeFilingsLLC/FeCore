using Fe.Core.Interfaces;
using Fe.Core.Interfaces.Attributes;
using Fe.MachineLearning.Interfaces.Actors;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.MachineLearning.Interfaces.Genetics
{
    public interface IGenAlgManager : IAttributeMap
    {
        #region Properties
        IActor Actor { get; }
        IEvaluator Evaluator { get; }
        #endregion

        #region Events

        #endregion

        #region Methods
        bool TryTrain(int iterations, double mutationRate, out IGenetic bestPerformer);
        #endregion
    }
}
