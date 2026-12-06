using Fe.Core.Interfaces.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.NeuralNets
{
    public interface INetwork : IAttributeMap, IIdentifiable, ISerializable
    {
        #region Properties
        string MemberId { get; set; }
        string Description { get; set; }
        #endregion
    }
}
