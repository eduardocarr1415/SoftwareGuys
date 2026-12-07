using System.IO;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace SoftwareGuys.Tests
{
    [InitializeOnLoad]
    public static class FrontendTestMenu
    {
        static TestRunnerApi runner;
        static FrontendTestMenu()
        {runner=ScriptableObject.CreateInstance<TestRunnerApi>();runner.RegisterCallbacks(new Report());}
        [MenuItem("Software Guys/Run Tests")]
        public static void Run()
        {
            runner.Execute(new ExecutionSettings(new Filter{testMode=TestMode.EditMode,assemblyNames=new[]{"SoftwareGuys.Tests"}}));
        }
        class Report:ICallbacks
        {
            public void RunStarted(ITestAdaptor tests){}
            public void TestStarted(ITestAdaptor test){}
            public void TestFinished(ITestResultAdaptor result){}
            public void RunFinished(ITestResultAdaptor result)
            {
                Directory.CreateDirectory("Evidence/Tests");TestRunnerApi.SaveResultToFile(result,"Evidence/Tests/ui-update-editmode.xml");
                Debug.Log("[SoftwareGuys UI] Pruebas terminadas. Informe: Evidence/Tests/ui-update-editmode.xml");
            }
        }
    }
}
