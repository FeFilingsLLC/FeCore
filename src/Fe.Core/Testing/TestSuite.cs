using Fe.Core.Interfaces.Testing;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Fe.Core.Testing
{
    public static class TestSuite
    {
        #region Members
        private static IList<ITestResult> _results = new List<ITestResult>();
        #endregion

        #region Properties
        public static IList<ITestResult> Results => _results;
        #endregion

        #region Methods
        public static void AddTestResult([CallerMemberName] string testName = "Unknown", bool passed = true, string message = "")
        {
            ITestResult result = new TestResult(testName, passed, message);

            lock (_results)
            {
                _results.Add(result);
            }
        }

        public static void ResetTests()
        {
            lock (_results) 
            { 
                _results.Clear();
            }
        }
        #endregion
    }
}
