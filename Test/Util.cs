using System;
using System.IO;
using System.Linq;

namespace Test;

public class Util
{
    private static readonly string MainProjectMainSolutionFile = "Schnitzel.sln";
    
    public static string ClientAppPath()
    {
        var currentDir = AppContext.BaseDirectory;
        DirectoryInfo? parentDir = Directory.GetParent(currentDir);
        while (parentDir is not null && parentDir.Exists && !parentDir.GetFiles().Any(f => f.Name == MainProjectMainSolutionFile))
        {
            parentDir = parentDir.Parent;
        }

        if (parentDir is not null && parentDir.GetFiles().Any(f => f.Name == MainProjectMainSolutionFile))
        {
            return parentDir.FullName + Path.DirectorySeparatorChar + "Schnitzel" + Path.DirectorySeparatorChar +
                   "ClientApp";
        }

        throw new FileNotFoundException("could not find ClientApp directory");
    }
    
    public static string TestPath()
    {
        var currentDir = AppContext.BaseDirectory;
        DirectoryInfo? parentDir = Directory.GetParent(currentDir);
        while (parentDir is not null && parentDir.Exists && !parentDir.GetFiles().Any(f => f.Name == MainProjectMainSolutionFile))
        {
            parentDir = parentDir.Parent;
        }

        if (parentDir is not null && parentDir.GetFiles().Any(f => f.Name == MainProjectMainSolutionFile))
        {
            return Path.Combine(parentDir.FullName, "Test");
            //return parentDir.FullName + Path.DirectorySeparatorChar + "Test";
        }

        throw new FileNotFoundException("could not find TestPath directory");
    }

}