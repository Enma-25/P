namespace Prestamos.Database;

using Microsoft.Data.Sqlite;

public class Database(string dbPath) {
    //Contruyo la cadena de conexion
    private readonly string _stringConnection = $"Data Source={dbPath}";

    //obtener la conexion abierta
    public SqliteConnection GetConnection() {
        var connection = new SqliteConnection(_stringConnection);
        connection.Open();

        return connection;
    }
}
