using System;

namespace Fe.Core.Interfaces.Graphs
{
    public class GraphChangedEventArgs : EventArgs
    {
        #region Properties
        public INode NewNode { get; }
        public INode OldNode { get; }
        public IEdge NewEdge { get; }
        public IEdge OldEdge { get; }
        #endregion

        #region Constructor
        public GraphChangedEventArgs(INode newNode, INode oldNode, IEdge newEdge, IEdge oldEdge)
        {
            NewNode = newNode;
            OldNode = oldNode;
            NewEdge = newEdge;
            OldEdge = oldEdge;
        }
        #endregion
    }

    public delegate void GraphChangedHandler(object sender, GraphChangedEventArgs e);

    public interface IGraph : IIdentifiable
    {
        #region Properties
        INode[] Nodes { get; }
        IEdge[] Edges { get; }
        #endregion

        #region Events
        event GraphChangedHandler GraphChanged;
        #endregion

        #region Methods
        bool TryAddNode(out INode newNode);
        bool TryRemoveNode(INode nodeToRemove);
        bool TryAddEdge(INode head, INode tail, out IEdge edge);
        bool TryRemoveEdge(IEdge edgeToRemove);
        #endregion
    }
}
