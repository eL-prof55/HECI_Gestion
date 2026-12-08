using System;
using System.Collections.Generic;
using System.Text;

namespace HECI_Gestion.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();

    public DateTime CreatedAt { get; protected set; }
    public Guid? CreatedBy { get; protected set; }
    public DateTime UpdatedAt { get; protected set; }
    public Guid? UpdatedBy { get; protected set; }

    public bool IsDeleted { get; protected set; }
    public DateTime? DeletedAt { get; protected set; }
    public Guid? DeletedBy { get; protected set; }
    public string? DeletedReason { get; protected set; }

    //Optimistic concurrency
    public byte[] RowVersion { get; protected set; } = Array.Empty<byte>();

    public void MarkAsCreated(Guid? userId, DateTime utcNow)
    {
        CreatedAt = utcNow;
        CreatedBy = userId;
    }

    public void MarkAsUpdated(Guid? userId, DateTime utcNow)
    {
        UpdatedAt = utcNow;
        UpdatedBy = userId;
    }

    public void MarkAsDeleted(Guid? userId, DateTime utcNow, string? reason = null)
    {
        IsDeleted = true;
        DeletedAt = utcNow;
        DeletedBy = userId;
        DeletedReason = reason;
    }
}