using Fe.Core.Interfaces.Queues;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Queues
{
    /// <summary>
    /// Priority queue
    ///  The first item has highest priority
    /// </summary>
    public class SimpleListQueue : PriorityQueue<IComparable>
    {
        #region Members
        private IList<IComparable> _queue = new List<IComparable>();
        #endregion

        #region Methods
        /// <summary>
        /// Add to the queue
        /// </summary>
        protected override bool _add(IComparable item)
        {
            // Base case
            if (_queue.Count == 0)
                _queue.Add(item);

            // Find insertion spot
            else
            {

                // Iterate through items
                for (int i = 0; i < _queue.Count; i++)
                {
                    IComparable cur = (IComparable)_queue[i];

                    if (cur.CompareTo(item) >= 0)
                        continue;

                    _queue.Insert(i, item);

                    return true;
                }

                // Add to end instead
                _queue.Add(item);

            }

            return true;
        }

        /// <summary>
        /// Get queue size
        /// </summary>
        protected override int _getSize()
        {
            return _queue.Count;
        }

        protected override IComparable _pop()
        {
            if (_queue.Count == 0)
                throw new Exception("No items in queue");

            IComparable item = _queue[0];
            _queue.RemoveAt(0);
            return item;
        }
        #endregion
    }
}
