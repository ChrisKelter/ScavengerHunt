using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Test.Configuration;

public class AngularClient : IDisposable
{
    private Process? _process;
    
    public Task Start()
    {
        StopAllNodeTasks();
        TestContext.Error.WriteLine("[AngularClient] Starting");
        if (_process != null) throw new InvalidOperationException("[AngularClient] already started");
        var completionSource = new TaskCompletionSource();

        var npmCommand = DetermineNpmCommand();
        
        _process = Process.Start(new ProcessStartInfo(npmCommand)
        {
            Arguments = "start",
            WorkingDirectory = Util.ClientAppPath(),
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true,
        });

        if (_process == null) completionSource.SetException(new Exception("[AngularClient] could not start node"));
        else
        {
            _process.BeginOutputReadLine();
            _process.BeginErrorReadLine();

            _process.ErrorDataReceived += (_, eventArgs) =>
            {
                if (eventArgs.Data?.Contains("ERR", StringComparison.InvariantCultureIgnoreCase) ?? false)
                {
                    TestContext.Error.WriteLine($"[AngularClient] Starting failed: {eventArgs.Data}");
                    completionSource.SetException(new Exception("[AngularClient] failed to start " + eventArgs.Data));
                }
            };
            _process.OutputDataReceived += (_, eventArgs) =>
            {
                // TestContext.Error.WriteLine($"[AngularClient] {eventArgs.Data}");
                if (eventArgs.Data?.Contains("open your browser") ?? false)
                {
                    TestContext.Error.WriteLine("[AngularClient] Running");
                    completionSource.SetResult();
                    _process.CancelOutputRead();
                    _process.CancelErrorRead();
                }
            };
        }

        return completionSource.Task;
    }
        
    public void Dispose()
    {
        TestContext.Error.WriteLine("Disposing Angular client");
        try
        {
            if (_process != null)
            {
                _process.CancelOutputRead();
                _process.CancelErrorRead();
                _process.Kill(true);
                _process.Dispose();
            }
        }catch{}
    }

    ~AngularClient()
    {
        Dispose();
    }

    /// <summary>
    /// https://stackoverflow.com/questions/12392913/process-start-and-path-environment-variable
    /// </summary>
    /// <returns></returns>
    public static string DetermineNpmCommand()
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
    
    public static void StopAllNodeTasks()
    {
        var nodeProcesses = Process.GetProcessesByName("node");
        foreach (var nodeProcess in nodeProcesses)
        {
            nodeProcess.Kill(true);
        }
    }

}
