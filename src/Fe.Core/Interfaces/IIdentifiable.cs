namespace Fe.Core.Interfaces
{
    public interface IIdentifiable : IUnique
    {
        #region Properties
        /// <summary>
        /// The unique identifier for
        ///  the abstract identity
        /// </summary>
        string Identifier { get; set; }
        #endregion
    }
}
