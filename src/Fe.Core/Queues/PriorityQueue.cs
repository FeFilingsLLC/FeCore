using Fe.Core.Interfaces;
using Fe.Core.Interfaces.Queues;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Queues
{
    public abstract class PriorityQueue<T> : IdentifiableBase, IPriorityQueue<T> where T : class, IComparable
    {
        #region Properties

        #region IPriorityQueue
        /// <summary>
        /// Get size of queue
        /// </summary>
        public int Size
        {
            get
            {
                try
                {
                    return _getSize();
                }
                catch
                {
                    Logging.Error("Unable to retrieve size for this queue");
                }
                return 0;
            }
        }
        #endregion

        #endregion

        #region Constructor

        #endregion

        #region Methods
        /// <summary>
        /// Add an item to the queue
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Add(T item)
        {
            try
            {
                return _add(item);
            }
            catch (Exception exc)
            {
                Logging.Error(exc);
            }
            return false;
        }

        /// <summary>
        /// Pop the head item
        /// </summary>
        /// <returns></returns>
        public T Pop()
        {
            try
            {
                return _pop();
            }
            catch (Exception exc)
            {
                Logging.Error(exc);
            }
            return null;
        }
        #endregion

        #region Abstract
        protected abstract bool _add(T item);
        protected abstract T _pop();
        protected abstract int _getSize();
        #endregion
    }
}
