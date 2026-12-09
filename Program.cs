using Prestamos.Database;
using Prestamos.Repositories;
using Prestamos.Screens;
using Prestamos.Services;

var db = new Database("Database/banco.db");
var prestamoRepository = new PrestamoRepository(db);
var service = new PrestamoService(prestamoRepository);
var screen = new PrestamoScreen(service);

screen.ShowScreen();
