namespace GymManagementSystem.Rules;

// A broken business rule: its message is safe to show the caller.
public class RuleException : Exception
{
    public RuleException(string message) : base(message) { }
}

public class ForbiddenException : RuleException
{
    public ForbiddenException(string message) : base(message) { }
}
