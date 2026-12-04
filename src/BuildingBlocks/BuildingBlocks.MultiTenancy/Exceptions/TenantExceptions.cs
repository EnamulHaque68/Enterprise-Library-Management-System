namespace LMS.BuildingBlocks.MultiTenancy.Exceptions;

public class TenantIsolationException : Exception
{
    public TenantIsolationException(string message) : base(message)
    {
    }

    public TenantIsolationException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

public class TenantNotFoundException : TenantIsolationException
{
    public string Identifier { get; }

    public TenantNotFoundException(string identifier) 
        : base($"Tenant with identifier '{identifier}' was not found.")
    {
        Identifier = identifier;
    }
}

public class TenantSuspendedException : TenantIsolationException
{
    public Guid TenantId { get; }

    public TenantSuspendedException(Guid tenantId, string status = "Suspended") 
        : base($"Tenant '{tenantId}' is currently {status}. Access is prohibited.")
    {
        TenantId = tenantId;
    }
}

public class TenantIdImmutableException : TenantIsolationException
{
    public Guid OriginalTenantId { get; }
    public Guid AttemptedTenantId { get; }

    public TenantIdImmutableException(Guid originalTenantId, Guid attemptedTenantId)
        : base($"TenantId cannot be modified on an existing record. Original: '{originalTenantId}', Attempted: '{attemptedTenantId}'.")
    {
        OriginalTenantId = originalTenantId;
        AttemptedTenantId = attemptedTenantId;
    }
}

public class CrossTenantAccessException : TenantIsolationException
{
    public Guid TargetTenantId { get; }
    public Guid CurrentTenantId { get; }

    public CrossTenantAccessException(Guid targetTenantId, Guid currentTenantId)
        : base($"Cross-tenant operation rejected: target entity belongs to Tenant '{targetTenantId}', but current context is Tenant '{currentTenantId}'.")
    {
        TargetTenantId = targetTenantId;
        CurrentTenantId = currentTenantId;
    }
}
