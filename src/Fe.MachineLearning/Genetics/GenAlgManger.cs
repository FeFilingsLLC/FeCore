using Fe.Core;
using Fe.MachineLearning.Interfaces.Actors;
using Fe.MachineLearning.Interfaces.Genetics;
using Fe.Attributes;
using System;

namespace Fe.MachineLearning.Genetics
{
    internal class GenAlgManager : LocalAttributeMap, IGenAlgManager
    {
        #region Members
        private IActor _actor;
        private IEvaluator _evaluator;
        private int _popSize;
        #endregion

        #region Properties
        /// <summary>
        /// No adding or removing
        /// </summary>
        public bool IsReadOnly => true;

        /// <summary>
        /// Get the actors
        /// </summary>
        public IActor Actor => _actor;

        /// <summary>
        /// Get the evaluators
        /// </summary>
        public IEvaluator Evaluator => _evaluator;

        #region Private

        #endregion

        #endregion

        #region Constructors
        public GenAlgManager(IActor actor, IEvaluator evaluator, int populationSize)
        {
            _actor = actor;
            _evaluator = evaluator;
            _popSize = populationSize;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Attempt to train the actor
        ///  against the evaluator
        /// </summary>
        public bool TryTrain(int iterations, double mutationRate, out IGenetic bestPerformer)
        {
            bestPerformer = null;

            try
            {
                // Holds reference to the best
                //  performing actor
                IGenetic bestActor;
                if (!_actor.TryCloneAndMutate(0, out bestActor))
                    throw new Exception("Failure to clone original actor");

                // Best evaluation result
                IEvaluationResult bestResult;
                _evaluator.TryEvaluation((IActor)bestActor, out bestResult);

                // Perform [iterations] number of loops
                for (int i = 0; i < iterations; i++)
                {
                    // Generate population
                    for (int p = 0; p < _popSize; p++)
                    {
                        IGenetic curChild;
                        if (!bestActor.TryCloneAndMutate(mutationRate, out curChild))
                            throw new Exception("Failure to clone best actor");

                        IEvaluationResult resultOfEval;

                        _evaluator.TryEvaluation((IActor)curChild, out resultOfEval);

                        if (resultOfEval.QuantifiedPerformance > bestResult.QuantifiedPerformance)
                        {
                            bestResult = resultOfEval;
                            bestActor = curChild;
                        }
                    }
                }

                bestPerformer = bestActor;

            }
            catch (Exception exc)
            {
                Logging.Error($"Error during training: {exc.Message}\n{exc.StackTrace}");

                return false;
            }

            return true;
        }
        #endregion
    }
}
