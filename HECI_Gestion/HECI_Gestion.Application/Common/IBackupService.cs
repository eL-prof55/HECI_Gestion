using System;
using System.Collections.Generic;
using System.Text;

namespace HECI_Gestion.Application.Common;

public interface IBackupService
{
    Task<string> CreateBackupAsync(string? reason=null, CancellationToken cancellationToken = default);
    Task RestoreBackupAsync(string backupFilePath, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BackupInfo>> GetBackupsAsync(CancellationToken cancellationToken = default);
}

public record BackupInfo(string FilePath, DateTime CreatedAt, long SizeInBytes, string? Reason);