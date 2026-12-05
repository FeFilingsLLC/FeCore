using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.Queues
{
    public interface IPriorityQueue<IComparable>
    {
        #region Properties
        int Size { get; }
        #endregion

        #region Methods
        bool Add(IComparable item);
        IComparable Pop();
        #endregion
    }
}
