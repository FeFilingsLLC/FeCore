using Fe.Core;
using Fe.Core.ClassFactory;
using Fe.Core.Interfaces.FileSystem;
using Fe.Core.Interfaces.Logging;
using Fe.Core.Interfaces.Registry;
using Fe.Data.Interfaces;
using Fe.MachineLearning.Interfaces.Actors;
using Fe.MachineLearning.Interfaces.Genetics;
using Fe.MachineLearning.UnitTests.TestEnv;
using Fe.Mathematics;
using Fe.Attributes;

namespace Fe.MachineLearning.UnitTests
{
    internal class StubActor : LocalAttributeMap, IActor
    {
        public string Seed => "None";

        public bool TryCloneAndMutate(double rate, out IGenetic output)
        {
            output = new StubActor();

            return true;
        }

        public bool TryCrossoverMutation(IGenetic genetic, double rate, out IGenetic output)
        {
            output = new StubActor();

            return true;
        }
    }
    internal class StubEvaluationResult : IdentifiableBase, IEvaluationResult
    {
        public Vector QuantifiedPerformance => new Vector(3);

        public string SerializedOutput => "None";

        public DateTime TimeStamp { get; private set; }

        public bool Deserialize(string input)
        {
            return true;
        }
        public StubEvaluationResult()
        {
            TimeStamp = DateTime.Now;
        }
    }
    internal class StubEvaluator : IdentifiableBase, IEvaluator
    {

        #region Properties
        public string SerializedOutput => "None";
        #endregion

        #region Constructor
        public StubEvaluator()
        {

        }
        #endregion

        #region Events
        public event EvaluationCompleteHandler? EvaluationCompleted;
        #endregion

        #region Methods
        public bool Deserialize(string input)
        {
            return true;
        }

        public bool TryEvaluation(IActor actor, out IEvaluationResult result)
        {
            result = new StubEvaluationResult();

            EvaluationCompleteArgs args = new EvaluationCompleteArgs(true, result);

            EvaluationCompleted?.Invoke(this, args);

            return true;
        }
        #endregion
    }

    public class MLTestContext : IDisposable
    {
        private static bool _isInitialized = false;

        public void Dispose()
        {
            // Disposal here
        }

        public MLTestContext()
        {
            Init();
        }

        private void Init()
        {
            if (_isInitialized)
                return;

            _isInitialized = true;

            // Logger
            ClassRegistry.RegisterImpl<ILogger>(typeof(WindowsLogger));

            // Registry
            ClassRegistry.RegisterImpl<IRegistry>(typeof(WindowsRegistry));

            // File system
            ClassRegistry.RegisterImpl<IFileSystem>(typeof(WindowsFileSystem));

            // Unit test data source
            ClassRegistry.RegisterImpl<IDataSource>(typeof(XUnitDataSource));

        }
    }
}
