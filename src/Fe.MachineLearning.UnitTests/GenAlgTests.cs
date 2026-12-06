using Fe.Core;
using Fe.Core.Interfaces.Attributes;
using Fe.MachineLearning.Interfaces.Actors;
using Fe.MachineLearning.Interfaces.Genetics;
using Fe.Mathematics;
using Fe.Attributes;

namespace Fe.MachineLearning.UnitTests
{
    #region Evaluation Result Class
    internal class PredPreyEvaluationResult : IdentifiableBase, IEvaluationResult
    {
        #region Properties
        public Vector QuantifiedPerformance { get; private set; }

        public string SerializedOutput => string.Empty;

        public DateTime TimeStamp { get; private set; }
        #endregion

        #region Constructor
        public PredPreyEvaluationResult(Vector performance)
        {
            TimeStamp = DateTime.Now;
            QuantifiedPerformance = performance;
        }
        #endregion

        #region Methods
        public bool Deserialize(string input)
        {
            return true;
        }
        #endregion
    }
    #endregion

    #region Evaluator Class
    internal class PredPreyEvaluator : IdentifiableBase, IEvaluator
    {
        #region Members
        private int _target;
        #endregion

        #region Properties
        /// <summary>
        /// No need for serialization for this unit test
        /// </summary>
        public string SerializedOutput => string.Empty;
        #endregion

        #region Events
        public event EvaluationCompleteHandler? EvaluationCompleted;
        #endregion

        #region Constructor
        public PredPreyEvaluator(int target)
        {
            _target = target;
        }
        #endregion

        #region Methods
        public bool Deserialize(string input)
        {
            return true;
        }

        public bool TryEvaluation(IActor actor, out IEvaluationResult result)
        {
            Vector performance = new Vector(1);

            if (!actor.TryGetAttribute(PredPreyActor.ACTOR_COLOR_ATT_ID, out ISBAttribute currentColorAtt))
                throw new Exception("No attribute for color during evaluation for the given actor");

            int denom = Math.Abs(((int)currentColorAtt.Value) - _target);
            performance[0] = 1.0/(denom + 1);

            result = new PredPreyEvaluationResult(performance);

            return true;
        }
        #endregion
    }
    #endregion

    #region Actor Class
    internal class PredPreyActor : LocalAttributeMap, IActor
    {
        #region Constants
        public const string ACTOR_COLOR_ATT_ID = "PredPreyActorColor";
        #endregion

        #region Properties
        public string Seed 
        {
            get
            {
                if (!TryGetAttribute(ACTOR_COLOR_ATT_ID, out var value))
                    throw new Exception("No attribute for color available");

                return $"{value.Value}";
            }
        }
        #endregion

        #region Constructor
        public PredPreyActor()
        {
            int randColor = Mathematics.Utility.Uniform(0, int.MaxValue);

            ISBAttribute colorAtt = new CoreAttribute(ACTOR_COLOR_ATT_ID, randColor, typeof(int));

            if (!TrySetAttribute(ACTOR_COLOR_ATT_ID, colorAtt))
                throw new Exception("Failed to set attribute in local attribute map");

        }
        #endregion

        #region Methods
        public bool TryCloneAndMutate(double rate, out IGenetic output)
        {
            output = new PredPreyActor();

            if (!TryGetAttribute(ACTOR_COLOR_ATT_ID, out ISBAttribute currentColorAtt))
                throw new Exception("No attribute for color during clone and mutate for this actor");

            int newColor = (int) (((int)currentColorAtt.Value ) + (Utility.Uniform(0, 1000) * rate));
            ISBAttribute newAtt = new CoreAttribute(ACTOR_COLOR_ATT_ID, newColor, typeof(int));
            if (!((IActor)output).TrySetAttribute(ACTOR_COLOR_ATT_ID, newAtt))
                throw new Exception("Failed to set new actor color in clone and mutate");

            return true;
        }

        public bool TryCrossoverMutation(IGenetic genetic, double rate, out IGenetic output)
        {
            output = new PredPreyActor();

            if (!TryGetAttribute(ACTOR_COLOR_ATT_ID, out ISBAttribute currentColorAtt))
                throw new Exception("No attribute for color during clone and mutate for this actor");


            if (!((IActor)genetic).TryGetAttribute(ACTOR_COLOR_ATT_ID, out ISBAttribute otherActorColor))
                throw new Exception("No attribute for color during clone and mutate for this actor");

            int newColor = (int)( (((int)currentColorAtt.Value) + (int)otherActorColor.Value)/2.0 + (Utility.Uniform(0, 10) * rate));
            ISBAttribute newAtt = new CoreAttribute(ACTOR_COLOR_ATT_ID, newColor, typeof(int));
            if (!((IActor)output).TrySetAttribute(ACTOR_COLOR_ATT_ID, newAtt))
                throw new Exception("Failed to set new actor color in clone and mutate");

            return true;
        }
        #endregion
    }
    #endregion

    public class GenAlgTests : IClassFixture<MLTestContext>
    {
        #region Members
        private MLTestContext mlContext;
        #endregion

        #region Constructor
        public GenAlgTests(MLTestContext testContext)
        {
            mlContext = testContext;
        }
        #endregion

        #region Tests
        [Fact]
        public void gen_alg_works()
        {
            int target = Utility.Uniform(0, int.MaxValue);
            IEvaluator evaluator = new PredPreyEvaluator(target);
            IActor origActor = new PredPreyActor();

            Assert.True(Factory.TryBuildGenAlgManager(evaluator, origActor, out IGenAlgManager manager));
            Assert.NotNull(manager);

            Assert.True(manager.TryTrain(100, .01, out IGenetic bestActor));
            Assert.NotNull(bestActor);

            Assert.True(origActor.TryGetAttribute(PredPreyActor.ACTOR_COLOR_ATT_ID, out ISBAttribute origColor));
            Assert.True(((IActor)bestActor).TryGetAttribute(PredPreyActor.ACTOR_COLOR_ATT_ID, out ISBAttribute finalColor));

            int final = (int)finalColor.Value;
            int start = (int)origColor.Value;

            Assert.True(Math.Abs(target - final) < Math.Abs(target - start));
        }
        #endregion
    }
}
