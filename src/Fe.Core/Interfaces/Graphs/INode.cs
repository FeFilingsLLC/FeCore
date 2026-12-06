using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Fe.Core.Interfaces.Graphs
{
    public interface INode : IIdentifiable
    {
        #region Properties
        IGraph Container { get; }
        IEdge[] ConnectedEdges { get; }
        #endregion

        #region Methods
        bool TryConnectNode(INode node, out IEdge newEdge);
        bool TryDisconnectEdge(IEdge edgeToDisconnect);
        #endregion
    }
}
