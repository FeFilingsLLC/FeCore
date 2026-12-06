using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces
{
    /// <summary>
    /// changed event type
    /// </summary>
    public enum ChangedEventType
    {
        Insterted,
        Popped
    }

    /// <summary>
    /// Changed event args
    /// </summary>
    public class ListChangedEventArgs
    {
        #region Properties
        public ChangedEventType EventType;
        public IChronological NewItem { get; }
        public IChronological OldItem { get; }
        #endregion

        #region Constructor
        public ListChangedEventArgs(ChangedEventType eventType, IChronological oldItem, IChronological newItem)
        {
            EventType = eventType;
            OldItem = oldItem;
            NewItem = newItem;
        }
        #endregion
    }

    /// <summary>
    /// List changed event 
    /// </summary>
    public delegate void ListChangedEvent(object sender, ListChangedEventArgs args);

    /// <summary>
    /// Chronological interface
    /// </summary>
    public interface IChronological : IComparable<IChronological>
    {
        #region Properties
        /// <summary>
        /// The timestamp of occurance
        /// </summary>
        DateTime Timestamp { get; }

        /// <summary>
        /// The previous event
        /// </summary>
        IChronological PreviousEvent { get; }

        /// <summary>
        /// The next event
        /// </summary>
        IChronological NextEvent { get; }
        #endregion

        #region Events
        /// <summary>
        /// On list changed event
        /// </summary>
        event ListChangedEvent ListChanged;
        #endregion

        #region Methods
        /// <summary>
        /// Insert a new event
        ///  into the chain
        /// </summary>
        void InsertChronological(IChronological newEvent);

        /// <summary>
        /// Pop and return
        ///  the imminent event
        /// </summary>
        IChronological PopChronological();

        /// <summary>
        /// Get the event at the given index
        ///  Does not alter list
        /// </summary>
        IChronological this[int index] { get; }
        #endregion
    }
}
