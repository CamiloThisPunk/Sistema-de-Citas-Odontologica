using DentalClinic.Domain.Entities;
using DentalClinic.Domain.Interfaces;
using DentalClinic.Infrastructure.Data;
using DentalClinic.Infrastructure;
using DentalClinic.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Threading.Tasks;

namespace DentalClinic.Tests;

[TestClass]
public class CitasValidationTests
{
    private DentalDbContext _context;
    private UnitOfWork _uow;
    private CitasController _controller;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<DentalDbContext>()
            .UseInMemoryDatabase(databaseName: "DentalClinicTestDb_Citas_" + Guid.NewGuid().ToString())
            .Options;

        _context = new DentalDbContext(options);
        _uow = new UnitOfWork(_context);

        var mockMapper = new Mock<AutoMapper.IMapper>();
        var mockNotif = new Mock<INotificationService>();
        var mockLogger = new Mock<ILogger<CitasController>>();

        _controller = new CitasController(_uow, mockMapper.Object, mockNotif.Object, mockLogger.Object);
    }

    [TestCleanup]
    public async Task Cleanup()
    {
        _context.Database.EnsureDeleted();
        await _context.DisposeAsync();
        await _uow.DisposeAsync();
        _controller.Dispose();
    }

    [TestMethod]
    public async Task VerificarDisponibilidad_WithNoOverlap_ShouldReturnDisponible()
    {
        // Arrange
        var servicio = new Servicio { Id = 1, Nombre = "Consulta", DuracionMinutos = 30, Activo = true };
        var paciente = new Paciente { Id = 1, Nombre = "Juan", Apellido = "Pérez", FechaNacimiento = DateTime.Now };
        
        await _uow.Servicios.AddAsync(servicio);
        await _uow.Pacientes.AddAsync(paciente);
        
        var citaExistente = new Cita
        {
            Id = 10,
            PacienteId = 1,
            ServicioId = 1,
            FechaHora = new DateTime(2025, 1, 1, 10, 0, 0), // 10:00 to 10:30
            Estado = DentalClinic.Domain.Enums.EstadoCita.Programada
        };
        await _uow.Citas.AddAsync(citaExistente);
        await _uow.SaveChangesAsync();

        // Act - Trying to book at 11:00
        var nuevaFechaHora = new DateTime(2025, 1, 1, 11, 0, 0);
        var result = await _controller.VerificarDisponibilidad(1, nuevaFechaHora, 1) as JsonResult;

        // Assert
        Assert.IsNotNull(result);
        dynamic data = result.Value;
        Assert.IsTrue(data.disponible);
    }

    [TestMethod]
    public async Task VerificarDisponibilidad_WithOverlap_ShouldReturnNoDisponible()
    {
        // Arrange
        var servicio = new Servicio { Id = 1, Nombre = "Consulta", DuracionMinutos = 30, Activo = true };
        var paciente = new Paciente { Id = 1, Nombre = "Juan", Apellido = "Pérez", FechaNacimiento = DateTime.Now };
        
        await _uow.Servicios.AddAsync(servicio);
        await _uow.Pacientes.AddAsync(paciente);
        
        var citaExistente = new Cita
        {
            Id = 10,
            PacienteId = 1,
            ServicioId = 1,
            FechaHora = new DateTime(2025, 1, 1, 10, 0, 0), // 10:00 to 10:30
            Estado = DentalClinic.Domain.Enums.EstadoCita.Programada
        };
        await _uow.Citas.AddAsync(citaExistente);
        await _uow.SaveChangesAsync();

        // Act - Trying to book at 10:15 (overlap)
        var nuevaFechaHora = new DateTime(2025, 1, 1, 10, 15, 0);
        var result = await _controller.VerificarDisponibilidad(1, nuevaFechaHora, 1) as JsonResult;

        // Assert
        Assert.IsNotNull(result);
        dynamic data = result.Value;
        Assert.IsFalse((bool)data.disponible);
        Assert.IsTrue(((string)data.mensaje).Contains("ya tiene una cita"));
    }

    [TestMethod]
    public async Task VerificarDisponibilidad_SameCitaId_ShouldIgnoreItselfAndReturnDisponible()
    {
        // Arrange
        var servicio = new Servicio { Id = 1, Nombre = "Consulta", DuracionMinutos = 30, Activo = true };
        var paciente = new Paciente { Id = 1, Nombre = "Juan", Apellido = "Pérez", FechaNacimiento = DateTime.Now };
        
        await _uow.Servicios.AddAsync(servicio);
        await _uow.Pacientes.AddAsync(paciente);
        
        var citaExistente = new Cita
        {
            Id = 10,
            PacienteId = 1,
            ServicioId = 1,
            FechaHora = new DateTime(2025, 1, 1, 10, 0, 0),
            Estado = DentalClinic.Domain.Enums.EstadoCita.Programada
        };
        await _uow.Citas.AddAsync(citaExistente);
        await _uow.SaveChangesAsync();

        // Act - Modifying the SAME appointment to 10:15
        var nuevaFechaHora = new DateTime(2025, 1, 1, 10, 15, 0);
        var result = await _controller.VerificarDisponibilidad(1, nuevaFechaHora, 1, citaId: 10) as JsonResult;

        // Assert
        Assert.IsNotNull(result);
        dynamic data = result.Value;
        Assert.IsTrue(data.disponible);
    }
}
