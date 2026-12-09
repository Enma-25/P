namespace Prestamos.Models;

public class Prestamo {
  public int Id { get; set; }
  public required string Fecha { get; set; }
  public double Cuota { get; set; }
  public required string Plazo { get; set; }
  public double Monto { get; set; }
}
