using Fe.Core;
using Fe.Core.Interfaces.Attributes;
using Fe.MachineLearning.Interfaces.Actors;
using Fe.MachineLearning.Interfaces.Genetics;
using Fe.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fe.MachineLearning.UnitTests
{
    public class FactoryTests : IClassFixture<MLTestContext>
    {
        private MLTestContext _context;

        public FactoryTests(MLTestContext testContext)
        {
            _context = testContext;
        }

        [Fact]
        public void factory_can_create_gen_alg_manager()
        {
            IEvaluator evaluator = new StubEvaluator();
            IActor actor = new StubActor();

            if (!Factory.TryBuildGenAlgManager(evaluator, actor, out IGenAlgManager manager))
                throw new Exception("Factory returned failure");

            if (manager == null)
                throw new Exception("Manager is null");
        }
    }
}
