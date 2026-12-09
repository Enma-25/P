using Prestamos.Services;
using Spectre.Console;

namespace Prestamos.Screens;

public class PrestamoScreen(PrestamoService prestamoService) {
  private readonly PrestamoService _prestamoService = prestamoService;

  private readonly (string Label, int Value)[] choices = [
    ("1. Mostrar préstamos", 1),
    ("2. Eliminar un préstamo", 2),
    ("3. Insertar un préstamo", 3),
    ("4. Actualizar un préstamo", 4),
    ("0. Salir", 0)
  ];

  public void ShowScreen() {
    AnsiConsole.Clear();

    var banner = new FigletText("Prestamos @app") {
      Color = Color.Blue,
      Justification = Justify.Center
    };

    AnsiConsole.Write(banner);

    while (true) {
      var prompts = new SelectionPrompt<(string Label, int Value)>()
        .Title("Indica la acción a realizar: ")
        .HighlightStyle(Color.Blue)
        .AddChoices(choices)
        .WrapAround()
        .UseConverter(c => c.Label);

      var option = AnsiConsole.Prompt(prompts);

      switch (option.Value) {
        case 1:
          AnsiConsole.Clear();

          if (!_prestamoService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]No hay préstamos para mostrar[/]");
            break;
          }

          var prestamos = _prestamoService.FindAll();

          var table = new Table()
            .Title("Lista de préstamos")
            .BorderColor(Color.Blue)
            .RoundedBorder();

          table.AddColumn("Id");
          table.AddColumn("Fecha");
          table.AddColumn("Monto");
          table.AddColumn("Cuota");
          table.AddColumn("Plazo");

          foreach (var prestamo in prestamos) {
            table.AddRow(
              prestamo.Id.ToString(),
              prestamo.Fecha,
              prestamo.Monto.ToString("0.00"),
              prestamo.Cuota.ToString("0.00"),
              prestamo.Plazo
            );
          }

          AnsiConsole.Write(table);
          break;

        case 2:
          AnsiConsole.Clear();

          if (!_prestamoService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]No hay préstamos para eliminar[/]");
            break;
          }

          var idEliminar = AnsiConsole.Ask<int>("Indica el id del préstamo a eliminar:");
          AnsiConsole.WriteLine();

          var confirmarEliminar = AnsiConsole.Confirm("¿Estás seguro que deseas eliminarlo?:");

          if (confirmarEliminar) {
            var deleted = _prestamoService.Delete(idEliminar);

            if (deleted > 0) {
              AnsiConsole.MarkupLine("\n[green]¡Préstamo eliminado![/]\n");
              break;
            }

            AnsiConsole.MarkupLine("\n[red]¡Préstamo no encontrado![/]\n");
            break;
          }

          AnsiConsole.MarkupLine("\n[red]Operación cancelada[/]\n");
          break;

        case 3:
          AnsiConsole.Clear();

          var fecha = AnsiConsole.Ask<string>("[blue]Indica la fecha del préstamo (dd-mm-aaaa): [/]");
          var monto = AnsiConsole.Ask<double>("[blue]Indica el monto del préstamo: [/]");
          var cuota = AnsiConsole.Ask<double>("[blue]Indica la cuota del préstamo: [/]");
          var plazo = AnsiConsole.Ask<string>("[blue]Indica el plazo del préstamo : [/]");

          if (string.IsNullOrWhiteSpace(fecha) || string.IsNullOrWhiteSpace(plazo)) {
            AnsiConsole.MarkupLine("\n[red]La fecha y el plazo no pueden estar vacíos.[/]\n");
            break;
          }

          if (monto <= 0 || cuota < 0) {
            AnsiConsole.MarkupLine("\n[red]El monto debe ser mayor que cero y la cuota no puede ser negativa.[/]\n");
            break;
          }

          AnsiConsole.WriteLine();
          var confirmarCrear = AnsiConsole.Confirm("¿Estás seguro?");

          if (!confirmarCrear) {
            AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");
            break;
          }

          var created = _prestamoService.Create(fecha, cuota, plazo, monto);

          if (created > 0) {
            AnsiConsole.MarkupLine("\n[green]Préstamo agregado.[/]\n");
          }
          else {
            AnsiConsole.MarkupLine("\n[red]No se pudo agregar el préstamo.[/]\n");
          }
          break;

        case 4:
          AnsiConsole.Clear();

          if (!_prestamoService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]No hay préstamos para actualizar[/]");
            break;
          }

          var idActualizar = AnsiConsole.Ask<int>("[blue]Indica el id del préstamo a actualizar: [/]");
          var nuevaFecha = AnsiConsole.Ask<string>("[blue]Nueva fecha (dd-mm-aaaa): [/]");
          var nuevoMonto = AnsiConsole.Ask<double>("[blue]Nuevo monto: [/]");
          var nuevaCuota = AnsiConsole.Ask<double>("[blue]Nueva cuota: [/]");
          var nuevoPlazo = AnsiConsole.Ask<string>("[blue]Nuevo plazo: [/]");

          if (string.IsNullOrWhiteSpace(nuevaFecha) || string.IsNullOrWhiteSpace(nuevoPlazo)) {
            AnsiConsole.MarkupLine("\n[red]La fecha y el plazo no pueden estar vacíos.[/]\n");
            break;
          }

          if (nuevoMonto <= 0 || nuevaCuota < 0) {
            AnsiConsole.MarkupLine("\n[red]El monto debe ser mayor que cero y la cuota no puede ser negativa.[/]\n");
            break;
          }

          var updated = _prestamoService.Update(
            idActualizar,
            nuevaFecha,
            nuevaCuota,
            nuevoPlazo,
            nuevoMonto
          );

          if (updated > 0) {
            AnsiConsole.MarkupLine("\n[green]¡Préstamo actualizado![/]\n");
          }
          else {
            AnsiConsole.MarkupLine("\n[red]¡Préstamo no encontrado![/]\n");
          }
          break;

        case 0:
          AnsiConsole.Clear();
          AnsiConsole.MarkupLine("[green]Fin de la aplicación.[/]");
          return;
      }
    }
  }
}
