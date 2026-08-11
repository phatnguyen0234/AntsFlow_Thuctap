using System.Collections.Generic;

public class LevelValidationResult
{
    public readonly List<string> errors =
        new List<string>();

    public readonly List<string> warnings =
        new List<string>();

    public bool IsValid => errors.Count == 0;

    public void AddError(string message)
    {
        errors.Add(message);
    }

    public void AddWarning(string message)
    {
        warnings.Add(message);
    }
}