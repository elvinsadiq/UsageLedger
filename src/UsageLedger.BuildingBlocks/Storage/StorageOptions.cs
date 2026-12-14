namespace UsageLedger.BuildingBlocks.Storage;

public sealed class StorageOptions
{
    public const string SectionName = "UsageLedger:Storage";

    public string DataDirectory { get; init; } = "data";

    public int BusyTimeoutSeconds { get; init; } = 5;

    public string BuildModuleConnectionString(string moduleDatabaseName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(moduleDatabaseName);

        foreach (var ch in moduleDatabaseName)
        {
            if (!char.IsAsciiLetterOrDigit(ch) && ch is not ('-' or '_'))
            {
                throw new ArgumentException(
                    "Module database name may only contain ASCII letters, digits, '-' or '_'.",
                    nameof(moduleDatabaseName));
            }
        }

        // Physical per-module SQLite files enforce strict schema isolation and avoid EnsureCreated collisions.
        Directory.CreateDirectory(DataDirectory);
        var dbPath = Path.Combine(DataDirectory, $"{moduleDatabaseName}.db");
        return $"Data Source={dbPath};Mode=ReadWriteCreate;Cache=Shared;Default Timeout={BusyTimeoutSeconds}";
    }
}
