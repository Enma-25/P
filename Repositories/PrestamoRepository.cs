namespace Prestamos.Repositories;

using Prestamos.Database;
using Prestamos.Models;

public class PrestamoRepository(Database database) {
  private readonly Database _database = database;

  public List<Prestamo> FindAll() {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = "SELECT id_prestamo, fecha, cuota, plazo, monto FROM prestamo ORDER BY id_prestamo";

    using var reader = command.ExecuteReader();

    List<Prestamo> prestamos = [];

    while (reader.Read()) {
      prestamos.Add(
        new Prestamo {
          Id = reader.GetInt32(0),
          Fecha = reader.GetString(1),
          Cuota = reader.IsDBNull(2) ? 0 : reader.GetDouble(2),
          Plazo = reader.GetString(3),
          Monto = reader.GetDouble(4)
        }
      );
    }

    return prestamos;
  }

  public int Delete(int id) {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = "DELETE FROM prestamo WHERE id_prestamo = @id";
    command.Parameters.AddWithValue("@id", id);

    return command.ExecuteNonQuery();
  }

  public bool ExistOne() {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = "SELECT EXISTS(SELECT 1 FROM prestamo)";

    return Convert.ToBoolean(command.ExecuteScalar());
  }

  public int Create(string fecha, double cuota, string plazo, double monto) {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = """
      INSERT INTO prestamo(fecha, cuota, plazo, monto)
      VALUES(@fecha, @cuota, @plazo, @monto)
    """;

    command.Parameters.AddWithValue("@fecha", fecha);
    command.Parameters.AddWithValue("@cuota", cuota);
    command.Parameters.AddWithValue("@plazo", plazo);
    command.Parameters.AddWithValue("@monto", monto);

    return command.ExecuteNonQuery();
  }

  public int Update(int id, string fecha, double cuota, string plazo, double monto) {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = """
      UPDATE prestamo SET
        fecha = @fecha,
        cuota = @cuota,
        plazo = @plazo,
        monto = @monto
      WHERE id_prestamo = @id
    """;

    command.Parameters.AddWithValue("@id", id);
    command.Parameters.AddWithValue("@fecha", fecha);
    command.Parameters.AddWithValue("@cuota", cuota);
    command.Parameters.AddWithValue("@plazo", plazo);
    command.Parameters.AddWithValue("@monto", monto);

    return command.ExecuteNonQuery();
  }
}
