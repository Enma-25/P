using Prestamos.Models;
using Prestamos.Repositories;

namespace Prestamos.Services;

public class PrestamoService(PrestamoRepository prestamoRepository) {
  private readonly PrestamoRepository _prestamoRepository = prestamoRepository;

  public List<Prestamo> FindAll() {
    return _prestamoRepository.FindAll();
  }

  public int Delete(int id) {
    return _prestamoRepository.Delete(id);
  }

  public bool ExistOne() {
    return _prestamoRepository.ExistOne();
  }

  public int Create(string fecha, double cuota, string plazo, double monto) {
    return _prestamoRepository.Create(fecha, cuota, plazo, monto);
  }

  public int Update(int id, string fecha, double cuota, string plazo, double monto) {
    return _prestamoRepository.Update(id, fecha, cuota, plazo, monto);
  }
}
