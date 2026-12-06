using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Queues
{
    public class BinaryTreeQueue : PriorityQueue<IComparable>
    {
        #region Members

        #endregion

        #region Properties

        #endregion

        #region Constructor
        public BinaryTreeQueue()
        {

        }
        #endregion

        #region Methods

        #endregion

        #region Abstract
        protected override bool _add(IComparable item)
        {
            throw new NotImplementedException();
        }

        protected override int _getSize()
        {
            throw new NotImplementedException();
        }

        protected override IComparable _pop()
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
