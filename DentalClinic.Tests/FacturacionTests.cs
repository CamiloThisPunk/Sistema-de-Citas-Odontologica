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
public class FacturacionTests
{
    private DentalDbContext _context;
    private UnitOfWork _uow;
    private FacturacionController _controller;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<DentalDbContext>()
            .UseInMemoryDatabase(databaseName: "DentalClinicTestDb_Facturacion_" + Guid.NewGuid().ToString())
            .Options;

        _context = new DentalDbContext(options);
        _uow = new UnitOfWork(_context);

        var mockMapper = new Mock<AutoMapper.IMapper>();
        var mockNotif = new Mock<INotificationService>();
        var mockLogger = new Mock<ILogger<FacturacionController>>();

        _controller = new FacturacionController(_uow, mockMapper.Object, mockNotif.Object, mockLogger.Object);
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
    public async Task CalcularTotal_ShouldReturnCorrectCalculations()
    {
        // Arrange
        var servicioA = new Servicio { Id = 1, Nombre = "Servicio A", Precio = 100, DuracionMinutos = 30 };
        var servicioB = new Servicio { Id = 2, Nombre = "Servicio B", Precio = 200, DuracionMinutos = 60 };
        await _uow.Servicios.AddAsync(servicioA);
        await _uow.Servicios.AddAsync(servicioB);

        var cita1 = new Cita { Id = 1, ServicioId = 1, PacienteId = 1, FechaHora = DateTime.Now };
        var cita2 = new Cita { Id = 2, ServicioId = 2, PacienteId = 1, FechaHora = DateTime.Now };
        await _uow.Citas.AddAsync(cita1);
        await _uow.Citas.AddAsync(cita2);

        await _uow.SaveChangesAsync();

        var ids = new int[] { 1, 2 };
        decimal impuesto = 15; // 15% tax

        // Act
        var result = await _controller.CalcularTotal(ids, impuesto) as JsonResult;

        // Assert
        Assert.IsNotNull(result);
        dynamic data = result.Value;
        
        // subtotal should be 100 + 200 = 300
        Assert.AreEqual(300m, data.subtotal);
        // tax should be 300 * 0.15 = 45
        Assert.AreEqual(45m, data.impuesto);
        // total should be 345
        Assert.AreEqual(345m, data.total);
    }

    [TestMethod]
    public async Task CalcularTotal_WithEmptyCitas_ShouldReturnZeroes()
    {
        // Arrange
        var ids = new int[] { };
        decimal impuesto = 15;

        // Act
        var result = await _controller.CalcularTotal(ids, impuesto) as JsonResult;

        // Assert
        Assert.IsNotNull(result);
        dynamic data = result.Value;
        
        Assert.AreEqual(0m, data.subtotal);
        Assert.AreEqual(0m, data.impuesto);
        Assert.AreEqual(0m, data.total);
    }
}
