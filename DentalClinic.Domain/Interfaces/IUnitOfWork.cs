using DentalClinic.Domain.Entities;

namespace DentalClinic.Domain.Interfaces;

/// <summary>
/// Unit of Work: groups all repositories under a single DbContext and
/// exposes transaction management so that multiple operations either
/// all succeed or all roll back.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    // ── Repositories ──────────────────────────────────────────────────────────
    IGenericRepository<Paciente>  Pacientes   { get; }
    IGenericRepository<Servicio>  Servicios   { get; }
    IGenericRepository<Cita>      Citas       { get; }
    IGenericRepository<Factura>   Facturas    { get; }
    IGenericRepository<Pago>      Pagos       { get; }

    // ── Persistence ───────────────────────────────────────────────────────────
    /// <summary>
    /// Saves all pending changes tracked by the DbContext.
    /// Does NOT wrap in a transaction; use BeginTransactionAsync/CommitAsync for that.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    // ── Transaction management ────────────────────────────────────────────────
    /// <summary>Begins an explicit database transaction.</summary>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>Saves all pending changes and commits the active transaction.</summary>
    Task<int> CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>Rolls back the active transaction without saving.</summary>
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
