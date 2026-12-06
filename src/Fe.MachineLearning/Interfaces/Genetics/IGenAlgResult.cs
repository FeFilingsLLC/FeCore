using Fe.Core.Interfaces;
using Fe.Core.Interfaces.Attributes;
using Fe.MachineLearning.Interfaces.Actors;
using System;

namespace Fe.MachineLearning.Interfaces.Genetics
{
    public interface IGenAlgResult : ITemporal, IAttributeMap
    {
        #region Properties
        IActor BestPerformer { get; }
        double BestFitness { get; }
        #endregion
    }
}
