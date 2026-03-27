using System.Diagnostics;
using System.Reflection;

namespace Automation.Common
{
    public static class LivingDocHelper
    {
        public static void EnsureResultsDir(Assembly testAssembly)
        {
            var root = FindSolutionRoot(AppContext.BaseDirectory) ?? AppContext.BaseDirectory;

            var projectName = testAssembly.GetName().Name ?? "Tests";
            var timestamp = DateTime.Now.ToString("yyyy_MM_dd__HH_mm_ss");

            var dir = Path.Combine(root, "results", projectName, timestamp);

            Environment.SetEnvironmentVariable("RESULTS_DIR", dir);

            Directory.CreateDirectory(dir);
        }

        public static void TryGenerateLivingDoc(Assembly testAssembly)
        {
            try
            {
                var resultsDir = Environment.GetEnvironmentVariable("RESULTS_DIR");
                if (string.IsNullOrWhiteSpace(resultsDir))
                    return;

                var asmPath = testAssembly.Location;
                var asmDir = Path.GetDirectoryName(asmPath);
                if (string.IsNullOrWhiteSpace(asmDir))
                    return;

                var execJsonSource = Path.Combine(asmDir, "TestExecution.json");
                if (!File.Exists(execJsonSource))
                    return;

                var execJson = Path.Combine(resultsDir, "TestExecution.json");
                File.Copy(execJsonSource, execJson, true);

                var root = FindSolutionRoot(asmDir) ?? asmDir;
                var toolsDir = Path.Combine(root, ".tools");

                Directory.CreateDirectory(toolsDir);

                var exe = Path.Combine(toolsDir, "livingdoc.exe");
                if (!File.Exists(exe))
                {
                    Run("dotnet", $"tool install --tool-path \"{toolsDir}\" SpecFlow.Plus.LivingDoc.CLI", root);

                    if (!File.Exists(exe))
                        return;
                }

                var output = Path.Combine(resultsDir, "LivingDoc.html");

                Run(exe, $"test-assembly \"{asmPath}\" -t \"{execJson}\" -o \"{output}\"", root);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        private static void Run(string file, string args, string cwd)
        {
            using var p = Process.Start(new ProcessStartInfo
            {
                FileName = file,
                Arguments = args,
                WorkingDirectory = cwd,
                UseShellExecute = false,
                CreateNoWindow = true
            });
            p?.WaitForExit();
        }

        private static string? FindSolutionRoot(string startPath)
        {
            for (var d = new DirectoryInfo(startPath); d != null; d = d.Parent)
                if (d.GetFiles("*.sln").Length > 0)
                    return d.FullName;

            return null;
        }
    }
}
