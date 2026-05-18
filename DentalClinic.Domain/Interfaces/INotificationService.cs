using DentalClinic.Domain.Entities;

namespace DentalClinic.Domain.Interfaces;

/// <summary>
/// Service contract for sending notifications related to dental appointments.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Sends a confirmation email when a new appointment is booked.
    /// </summary>
    Task SendAppointmentConfirmationAsync(Cita cita, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a reminder email N hours before the appointment.
    /// </summary>
    Task SendAppointmentReminderAsync(Cita cita, int horasAntes = 24, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a cancellation email when an appointment is cancelled.
    /// </summary>
    Task SendAppointmentCancellationAsync(Cita cita, string? motivo = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends an invoice email with the full details to the patient.
    /// </summary>
    Task SendInvoiceAsync(Factura factura, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a payment receipt email after a payment is registered.
    /// </summary>
    Task SendPaymentReceiptAsync(Pago pago, CancellationToken cancellationToken = default);
}
