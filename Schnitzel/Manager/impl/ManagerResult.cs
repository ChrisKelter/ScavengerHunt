using System.Globalization;
using Microsoft.AspNetCore.Identity;

namespace Schnitzel.Manager.impl;

/// <summary>
/// ManagerResult describes if the manipulation of the database (save, create, update delete) has been successful or failed.
/// If it has been failed additional information will be stored and accessible in the <see cref="Errors"/> field.
/// </summary>
public class ManagerResult
{
    public bool Succeeded { get; protected set; }
    public IEnumerable<string> Errors => _errors;
    private readonly List<string> _errors = new();
    
    private static readonly ManagerResult _success = new ManagerResult { Succeeded = true };
    
    /// <summary>
    /// Returns the Success <see cref="ManagerResult"/>
    /// </summary>
    public static ManagerResult Success => _success;

    /// <summary>
    /// Creates a new <see cref="ManagerResult"/> form the .net Identity Result <paramref name="result"/>
    /// </summary>
    /// <param name="result">from which the <see cref="ManagerResult"/> should be created</param>
    /// <returns>the object</returns>
    public static ManagerResult FromIdentityResult(IdentityResult result)
    {
        if (result.Succeeded)
            return _success;
        return Failed(result.Errors.Select(r => r.Description).ToArray());
    }
    
    /// <summary>
    /// Creates a new failed result with the passed <paramref name="errors"/>
    /// </summary>
    /// <param name="errors">list of errors</param>
    /// <returns>the object</returns>
    public static ManagerResult Failed(params string[] errors)
    {
        var result = new ManagerResult { Succeeded = false };
        result._errors.AddRange(errors);
        return result;
    }
    
    public override string ToString()
    {
        return Succeeded ?
            "Succeeded" :
            string.Format(CultureInfo.InvariantCulture, "{0} : {1}", "Failed", string.Join(",", Errors.ToList()));
    }
}