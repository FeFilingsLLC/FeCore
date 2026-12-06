namespace Fe.MachineLearning.Interfaces.Genetics
{
    public interface IGenetic
    {
        #region Properties
        /// <summary>
        /// Similar to the DNA of
        ///  an organism. Used to
        ///  create this instance
        /// </summary>
        string Seed { get; }
        #endregion

        #region Methods
        /// <summary>
        /// Clone this instance and mutate
        /// </summary>
        bool TryCloneAndMutate(double rate, out IGenetic output);

        /// <summary>
        /// Use another instance to
        ///  create a blended clone
        ///  with mutations
        /// </summary>
        bool TryCrossoverMutation(IGenetic genetic, double rate, out IGenetic output);
        #endregion
    }
}
