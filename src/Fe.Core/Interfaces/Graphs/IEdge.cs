using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.Graphs
{
    public interface IEdge : IIdentifiable
    {
        #region Properties
        INode Head { get; }
        INode Tail { get; }
        #endregion
    }
}
