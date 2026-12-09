# QuintoProyecto

Aplicación de consola en C# (.NET) para la gestión de préstamos con SQLite.

## Funciones
- Mostrar los préstamos registrados.
- Insertar, actualizar y eliminar préstamos.

## Base de datos
`Database/banco.db` con la tabla:
- `prestamo`: fecha, cuota, plazo y monto.

## Dependencias principales
- Spectre.Console (interfaz interactiva en consola)
- Microsoft.Data.Sqlite (acceso y consultas a la base de datos SQLite)

## Ejecutar
```bash
dotnet run
```
