using Fe.Core.Interfaces.Testing;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Testing
{
    public class TestResult : ITestResult
    {
        #region Properties
        public string TestName { get; }
        public bool Passed { get; }
        public string Message { get; }
        #endregion

        #region Constructor
        public TestResult(string testName, bool passed, string message)
        {
            TestName = testName;
            Passed = passed;
            Message = message;
        }
        #endregion
    }
}
