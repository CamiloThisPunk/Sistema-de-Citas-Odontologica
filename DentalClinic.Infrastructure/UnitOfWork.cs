using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using DentalClinic.Domain.Entities;
using DentalClinic.Domain.Interfaces;
using DentalClinic.Infrastructure.Data;
using DentalClinic.Infrastructure.Repositories;

namespace DentalClinic.Infrastructure;

/// <summary>
/// Unit of Work implementation.
/// Owns the DentalDbContext lifetime and coordinates all repositories
/// so that changes are saved or rolled back atomically.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly DentalDbContext _context;
    private IDbContextTransaction? _currentTransaction;

    // ── Lazily instantiated repositories ─────────────────────────────────────
    private IGenericRepository<Paciente>? _pacientes;
    private IGenericRepository<Servicio>? _servicios;
    private IGenericRepository<Cita>?     _citas;
    private IGenericRepository<Factura>?  _facturas;
    private IGenericRepository<Pago>?     _pagos;

    public UnitOfWork(DentalDbContext context)
    {
        _context = context;
    }

    // ── Repository accessors (lazy initialization) ────────────────────────────
    public IGenericRepository<Paciente> Pacientes
        => _pacientes ??= new GenericRepository<Paciente>(_context);

    public IGenericRepository<Servicio> Servicios
        => _servicios ??= new GenericRepository<Servicio>(_context);

    public IGenericRepository<Cita> Citas
        => _citas ??= new GenericRepository<Cita>(_context);

    public IGenericRepository<Factura> Facturas
        => _facturas ??= new GenericRepository<Factura>(_context);

    public IGenericRepository<Pago> Pagos
        => _pagos ??= new GenericRepository<Pago>(_context);

    // ── Persistence ───────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);

    // ── Transaction management ────────────────────────────────────────────────

    /// <inheritdoc/>
    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is not null)
            throw new InvalidOperationException(
                "Ya existe una transacción activa. Haz commit o rollback antes de iniciar una nueva.");

        _currentTransaction = await _context.Database
            .BeginTransactionAsync(cancellationToken);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Saves all pending EF changes first, then commits the database transaction.
    /// If either step fails the transaction is rolled back automatically.
    /// </remarks>
    public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is null)
            throw new InvalidOperationException(
                "No hay ninguna transacción activa. Llama a BeginTransactionAsync primero.");

        try
        {
            int affectedRows = await _context.SaveChangesAsync(cancellationToken);
            await _currentTransaction.CommitAsync(cancellationToken);
            return affectedRows;
        }
        catch
        {
            await RollbackAsync(cancellationToken);
            throw;
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    /// <inheritdoc/>
    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is null) return;

        try
        {
            await _currentTransaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    // ── Disposal ──────────────────────────────────────────────────────────────

    private async Task DisposeTransactionAsync()
    {
        if (_currentTransaction is not null)
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        await DisposeTransactionAsync();
        await _context.DisposeAsync();
    }
}
