using Microsoft.Data.Sqlite;

namespace ToneVault.Desktop;

internal static class DesktopLibrary
{
    public static string Prepare(string folder, string[] args)
    {
        Directory.CreateDirectory(folder);
        string database = Path.Combine(folder, "tonevault.db");
        if (args.Length == 0) return ConnectionString(database);
        if (args.Length != 2 || args[0] != "--import-database")
            throw new ArgumentException("O argumento disponível é --import-database seguido do caminho da biblioteca.");
        if (File.Exists(database)) return ConnectionString(database);

        // SQLite's backup API also reads committed changes that are still in the WAL.
        string staging = Path.Combine(folder, $"import-{Guid.NewGuid():N}.tmp");
        try
        {
            using (var source = new SqliteConnection(ConnectionString(args[1], SqliteOpenMode.ReadOnly)))
            using (var copy = new SqliteConnection(ConnectionString(staging)))
            {
                source.Open();
                using var check = source.CreateCommand();
                check.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Presets'";
                if (Convert.ToInt64(check.ExecuteScalar()) != 1)
                    throw new InvalidDataException("A base de dados selecionada não contém presets do ToneVault.");
                copy.Open();
                source.BackupDatabase(copy);
            }
            File.Move(staging, database);
        }
        finally
        {
            File.Delete(staging);
        }
        return ConnectionString(database);
    }

    private static string ConnectionString(string path, SqliteOpenMode mode = SqliteOpenMode.ReadWriteCreate) =>
        new SqliteConnectionStringBuilder { DataSource = Path.GetFullPath(path), Mode = mode, Pooling = false }.ToString();
}
