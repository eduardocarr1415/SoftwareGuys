using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace SoftwareGuys.Editor
{
    // Local project maintenance entry point; jobs are consumed once on Unity's main thread.
    [InitializeOnLoad]
    public static class PartyEditorJobs
    {
        static double nextCheck;
        static PartyEditorJobs(){EditorApplication.update+=Tick;}
        static void Tick()
        {
            if(EditorApplication.timeSinceStartup<nextCheck||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            nextCheck=EditorApplication.timeSinceStartup+1;
            string file=".internal/party-job.txt";if(!File.Exists(file))return;
            if(EditorApplication.isPlaying){EditorApplication.isPlaying=false;return;}
            string job=File.ReadAllText(file).Trim();File.Delete(file);
            try
            {
                if(job=="recompile"){UnityEditor.Compilation.CompilationPipeline.RequestScriptCompilation(UnityEditor.Compilation.RequestScriptCompilationOptions.CleanBuildCache);File.WriteAllText(file,"tests");}
                else if(job=="build")SoftwareGuysProjectSetup.BuildWindows();
                else if(job=="upgrade")PartyParkourUpgrade.Upgrade();
                else if(job=="tests")
                {
                    var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("SoftwareGuys.Tests.FrontendTestMenu")).First(t=>t!=null);
                    type.GetMethod("Run").Invoke(null,null);
                }
                File.WriteAllText(".internal/party-job-result.txt",job+" completed "+DateTime.UtcNow.ToString("o"));
            }
            catch(Exception e){File.WriteAllText(".internal/party-job-result.txt",job+" FAILED "+e);Debug.LogException(e);}
        }
    }
}
