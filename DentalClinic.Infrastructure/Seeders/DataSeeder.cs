using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using DentalClinic.Domain.Entities;
using DentalClinic.Domain.Enums;
using DentalClinic.Infrastructure.Data;

namespace DentalClinic.Infrastructure.Seeders;

/// <summary>
/// Populates the database with essential reference data and sample records
/// when the database is empty. Safe to call on every startup (idempotent).
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(DentalDbContext context, ILogger logger)
    {
        // ── 1. Servicios (reference data — always required) ──────────────────
        if (!await context.Servicios.AnyAsync())
        {
            logger.LogInformation("Seeding Servicios…");

            var servicios = new List<Servicio>
            {
                new() { Nombre = "Limpieza Dental",            Descripcion = "Profilaxis y eliminación de sarro.",                   Precio = 500.00m,  DuracionMinutos = 45,  Activo = true },
                new() { Nombre = "Extracción Simple",          Descripcion = "Extracción de pieza dental sin complicaciones.",        Precio = 800.00m,  DuracionMinutos = 30,  Activo = true },
                new() { Nombre = "Extracción de Muela",        Descripcion = "Extracción de tercer molar.",                          Precio = 1500.00m, DuracionMinutos = 60,  Activo = true },
                new() { Nombre = "Blanqueamiento Dental",      Descripcion = "Tratamiento estético de blanqueamiento profesional.",   Precio = 2500.00m, DuracionMinutos = 90,  Activo = true },
                new() { Nombre = "Empaste (Resina)",           Descripcion = "Restauración dental con resina compuesta.",            Precio = 700.00m,  DuracionMinutos = 40,  Activo = true },
                new() { Nombre = "Radiografía Periapical",     Descripcion = "Radiografía individual de diente.",                    Precio = 250.00m,  DuracionMinutos = 15,  Activo = true },
                new() { Nombre = "Ortodoncia – Consulta",      Descripcion = "Evaluación y plan de tratamiento ortodóntico.",        Precio = 400.00m,  DuracionMinutos = 30,  Activo = true },
                new() { Nombre = "Carilla de Porcelana",       Descripcion = "Laminado estético de porcelana por pieza.",            Precio = 4500.00m, DuracionMinutos = 120, Activo = true },
                new() { Nombre = "Endodoncia (Conducto)",      Descripcion = "Tratamiento de canal radicular.",                      Precio = 3200.00m, DuracionMinutos = 90,  Activo = true },
                new() { Nombre = "Revisión General",           Descripcion = "Examen clínico completo de la cavidad bucal.",         Precio = 350.00m,  DuracionMinutos = 20,  Activo = true },
                new() { Nombre = "Prótesis Parcial",           Descripcion = "Prótesis dental parcial removible.",                   Precio = 6000.00m, DuracionMinutos = 60,  Activo = true },
                new() { Nombre = "Corona de Porcelana",        Descripcion = "Corona dental completa de porcelana.",                 Precio = 5500.00m, DuracionMinutos = 90,  Activo = true },
            };

            await context.Servicios.AddRangeAsync(servicios);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} servicios.", servicios.Count);
        }

        // ── 2. Pacientes de muestra ───────────────────────────────────────────
        if (!await context.Pacientes.AnyAsync())
        {
            logger.LogInformation("Seeding Pacientes…");

            var ahora = DateTime.UtcNow;
            var pacientes = new List<Paciente>
            {
                new()
                {
                    Nombre          = "Ana",
                    Apellido        = "Martínez",
                    FechaNacimiento = new DateTime(1990, 4, 15),
                    Telefono        = "9999-1001",
                    Email           = "ana.martinez@ejemplo.com",
                    Direccion       = "Col. Centro, Calle 1, #101",
                    Activo          = true,
                    FechaRegistro   = ahora.AddMonths(-6)
                },
                new()
                {
                    Nombre          = "Carlos",
                    Apellido        = "Rodríguez",
                    FechaNacimiento = new DateTime(1985, 8, 22),
                    Telefono        = "9999-1002",
                    Email           = "carlos.rodriguez@ejemplo.com",
                    Direccion       = "Res. Las Palmas, Bloque 3, Apto 2B",
                    Activo          = true,
                    FechaRegistro   = ahora.AddMonths(-4)
                },
                new()
                {
                    Nombre          = "María",
                    Apellido        = "López",
                    FechaNacimiento = new DateTime(1978, 12, 5),
                    Telefono        = "9999-1003",
                    Email           = "maria.lopez@ejemplo.com",
                    Direccion       = "Barrio El Roble, Ave. Principal",
                    Activo          = true,
                    FechaRegistro   = ahora.AddMonths(-3)
                },
                new()
                {
                    Nombre          = "Roberto",
                    Apellido        = "Hernández",
                    FechaNacimiento = new DateTime(1995, 3, 18),
                    Telefono        = "9999-1004",
                    Email           = "roberto.hernandez@ejemplo.com",
                    Direccion       = "Col. Kennedy, Blvd Norte",
                    Activo          = true,
                    FechaRegistro   = ahora.AddMonths(-2)
                },
                new()
                {
                    Nombre          = "Sofía",
                    Apellido        = "García",
                    FechaNacimiento = new DateTime(2000, 7, 30),
                    Telefono        = "9999-1005",
                    Email           = "sofia.garcia@ejemplo.com",
                    Direccion       = "Colonia Nueva Suyapa",
                    Activo          = true,
                    FechaRegistro   = ahora.AddMonths(-1)
                },
                new()
                {
                    Nombre          = "Jorge",
                    Apellido        = "Mejía",
                    FechaNacimiento = new DateTime(1970, 11, 14),
                    Telefono        = "9999-1006",
                    Email           = null, // no email — tests graceful skip
                    Direccion       = "Los Pinos, Tegucigalpa",
                    Activo          = true,
                    FechaRegistro   = ahora.AddDays(-20)
                },
                new()
                {
                    Nombre          = "Lucía",
                    Apellido        = "Ramos",
                    FechaNacimiento = new DateTime(1988, 2, 9),
                    Telefono        = "9999-1007",
                    Email           = "lucia.ramos@ejemplo.com",
                    Direccion       = "Res. Miramontes, Casa 15",
                    Activo          = false, // inactive patient
                    FechaRegistro   = ahora.AddMonths(-8)
                },
                new()
                {
                    Nombre          = "Diego",
                    Apellido        = "Flores",
                    FechaNacimiento = new DateTime(1993, 9, 25),
                    Telefono        = "9999-1008",
                    Email           = "diego.flores@ejemplo.com",
                    Direccion       = "Bo. Abajo, Comayagüela",
                    Activo          = true,
                    FechaRegistro   = ahora.AddDays(-10)
                },
            };

            await context.Pacientes.AddRangeAsync(pacientes);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} pacientes.", pacientes.Count);
        }

        // ── 3. Citas de muestra (only when both Pacientes and Servicios exist) ─
        if (!await context.Citas.AnyAsync())
        {
            logger.LogInformation("Seeding Citas…");

            // Fetch IDs by name to avoid hard-coded assumptions
            var p = await context.Pacientes
                .Where(p => p.Activo)
                .OrderBy(p => p.Id)
                .Take(5)
                .ToListAsync();

            var sLimpieza   = await context.Servicios.FirstAsync(s => s.Nombre == "Limpieza Dental");
            var sExtraccion = await context.Servicios.FirstAsync(s => s.Nombre == "Extracción Simple");
            var sRevision   = await context.Servicios.FirstAsync(s => s.Nombre == "Revisión General");
            var sEmpaste    = await context.Servicios.FirstAsync(s => s.Nombre == "Empaste (Resina)");
            var sBlanq      = await context.Servicios.FirstAsync(s => s.Nombre == "Blanqueamiento Dental");

            var hoy  = DateTime.UtcNow.Date;

            var citas = new List<Cita>
            {
                // Past – completed
                new() { PacienteId = p[0].Id, ServicioId = sLimpieza.Id,   FechaHora = hoy.AddDays(-15).AddHours(9),  Estado = EstadoCita.Completada, Notas = "Sin observaciones." },
                new() { PacienteId = p[1].Id, ServicioId = sRevision.Id,   FechaHora = hoy.AddDays(-10).AddHours(10), Estado = EstadoCita.Completada, Notas = "Se recomienda seguimiento." },
                new() { PacienteId = p[2].Id, ServicioId = sExtraccion.Id, FechaHora = hoy.AddDays(-7).AddHours(11),  Estado = EstadoCita.Completada, Notas = "Extracción exitosa." },

                // Past – no-show / cancelled
                new() { PacienteId = p[0].Id, ServicioId = sEmpaste.Id,    FechaHora = hoy.AddDays(-5).AddHours(14),  Estado = EstadoCita.NoAsistio,  Notas = null },
                new() { PacienteId = p[3].Id, ServicioId = sBlanq.Id,      FechaHora = hoy.AddDays(-3).AddHours(9),   Estado = EstadoCita.Cancelada,  Notas = "Paciente canceló por enfermedad." },

                // Today – in process
                new() { PacienteId = p[1].Id, ServicioId = sLimpieza.Id,   FechaHora = hoy.AddHours(8).AddMinutes(30), Estado = EstadoCita.Confirmada, Notas = "Llegar 10 min antes." },

                // Upcoming – scheduled
                new() { PacienteId = p[2].Id, ServicioId = sRevision.Id,   FechaHora = hoy.AddDays(1).AddHours(9),    Estado = EstadoCita.Programada, Notas = null },
                new() { PacienteId = p[3].Id, ServicioId = sEmpaste.Id,    FechaHora = hoy.AddDays(2).AddHours(10),   Estado = EstadoCita.Programada, Notas = null },
                new() { PacienteId = p[4].Id, ServicioId = sBlanq.Id,      FechaHora = hoy.AddDays(3).AddHours(11),   Estado = EstadoCita.Programada, Notas = null },
                new() { PacienteId = p[0].Id, ServicioId = sLimpieza.Id,   FechaHora = hoy.AddDays(7).AddHours(9),    Estado = EstadoCita.Programada, Notas = "Control semestral." },
            };

            await context.Citas.AddRangeAsync(citas);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} citas.", citas.Count);
        }

        // ── 4. Factura + Pago de muestra ──────────────────────────────────────
        if (!await context.Facturas.AnyAsync())
        {
            logger.LogInformation("Seeding Facturas y Pagos de muestra…");

            var citasCompletadas = await context.Citas
                .Include(c => c.Servicio)
                .Where(c => c.Estado == EstadoCita.Completada && c.FacturaId == null)
                .Take(2)
                .ToListAsync();

            if (citasCompletadas.Count > 0)
            {
                var primerPacienteId = citasCompletadas[0].PacienteId;
                var subtotal = citasCompletadas
                    .Where(c => c.PacienteId == primerPacienteId)
                    .Sum(c => c.Servicio.Precio);

                decimal impPct = 15m;
                decimal total  = subtotal * (1 + impPct / 100m);

                var factura = new Factura
                {
                    NumeroFactura      = "F-SEED-001",
                    PacienteId         = primerPacienteId,
                    FechaEmision       = DateTime.UtcNow.AddDays(-14),
                    Subtotal           = subtotal,
                    PorcentajeImpuesto = impPct,
                    Total              = total,
                    Estado             = EstadoFactura.ParcialmentePagada
                };

                await context.Facturas.AddAsync(factura);
                await context.SaveChangesAsync();

                // Link citas to factura
                foreach (var c in citasCompletadas.Where(c => c.PacienteId == primerPacienteId))
                {
                    c.FacturaId = factura.Id;
                    context.Citas.Update(c);
                }

                // Register a partial payment
                var pago = new Pago
                {
                    FacturaId     = factura.Id,
                    Monto         = subtotal, // paid the subtotal, leaving tax pending
                    FechaPago     = DateTime.UtcNow.AddDays(-13),
                    MetodoPago    = MetodoPago.Efectivo,
                    Referencia    = null,
                    Observaciones = "Pago parcial en efectivo."
                };

                await context.Pagos.AddAsync(pago);
                await context.SaveChangesAsync();

                logger.LogInformation("Seeded 1 factura de muestra (F-SEED-001) con 1 pago parcial.");
            }
        }
    }
}
