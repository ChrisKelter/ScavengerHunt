using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Test.Configuration;

public class AngularBuild
{
    /// <summary>
    /// https://stackoverflow.com/questions/12392913/process-start-and-path-environment-variable
    /// </summary>
    /// <returns></returns>
    private static string DetermineNpmCommand()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return "npm";

        var environmentPath = Environment.GetEnvironmentVariable("PATH");
        if (environmentPath is not null)
        {
            var paths = environmentPath.Split(';');
            var npmCommand =paths.Select(x => Path.Combine(x, "npm.cmd"))
                .Where(File.Exists)
                .FirstOrDefault();

            return npmCommand ?? "npm";
        }

        return "npm";
    }

    public static void Build()
    {
        if (NoBuildRequired())
        {
            TestContext.Error.WriteLine("[AngularBuild] Compiled angular resources are up to date");
             return;
        }
        
        TestContext.Error.WriteLine("[AngularBuild] Starting");

        var npmCommand = DetermineNpmCommand();
        
        Process? process = Process.Start(new ProcessStartInfo(npmCommand)
        {
            Arguments = "run build_test",
            WorkingDirectory = Util.ClientAppPath(),
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true,
        });

        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        process.ErrorDataReceived += (_, eventArgs) =>
        {
            if (eventArgs.Data?.Contains("ERR", StringComparison.InvariantCultureIgnoreCase) ?? false)
            {
                TestContext.Error.WriteLine($"[AngularBuild] Starting failed: {eventArgs.Data}");
                throw new Exception("[AngularBuild] failed to build " + eventArgs.Data);
            }
        };
        process.OutputDataReceived += (_, eventArgs) =>
        {
            // TestContext.Error.WriteLine($"[AngularClient] {eventArgs.Data}");
            if (eventArgs.Data?.Contains("Build at:") ?? false)
            {
                TestContext.Error.WriteLine("[AngularBuild] successful finished");
                process.CancelOutputRead();
                process.CancelErrorRead();
            }
        };

        process.WaitForExit();
    }

    private static bool NoBuildRequired()
    {
        var clientAppPath = Path.Combine(Util.ClientAppPath(), "src");
        var wwwrootPath = Path.Combine(Util.TestPath(), "wwwroot");
        
        // wwwroot does not exit -> build required
        if (!Directory.Exists(wwwrootPath))
        {
            return false;
        }
        
        // write to wwwrootPath is earlier than to clientAppPath (t1 later than t2 -> < 0 is ture)
        return DateTime.Compare(Directory.GetLastWriteTime(wwwrootPath), Directory.GetLastWriteTime(clientAppPath)) > 0;
    }
}