using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using DentalClinic.Domain.Entities;
using DentalClinic.Domain.Enums;
using DentalClinic.Domain.Interfaces;
using DentalClinic.Infrastructure.Options;

namespace DentalClinic.Infrastructure.Services;

/// <summary>
/// Sends transactional emails for appointment, invoice and payment events
/// using MailKit over SMTP.
/// </summary>
public sealed class EmailService : INotificationService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
    {
        _settings = settings.Value;
        _logger   = logger;
    }

    // ── INotificationService ──────────────────────────────────────────────────

    /// <inheritdoc/>
    public async Task SendAppointmentConfirmationAsync(Cita cita, CancellationToken cancellationToken = default)
    {
        var paciente = cita.Paciente
            ?? throw new ArgumentException("La cita debe incluir el paciente para enviar la notificación.", nameof(cita));

        if (string.IsNullOrWhiteSpace(paciente.Email))
        {
            _logger.LogWarning("El paciente {PacienteId} no tiene email registrado. Se omite la confirmación de cita {CitaId}.",
                paciente.Id, cita.Id);
            return;
        }

        var subject = $"Confirmación de cita – {cita.FechaHora:dddd dd 'de' MMMM 'de' yyyy, HH:mm}";
        var body = BuildAppointmentHtml(
            titulo:   "✅ Tu cita ha sido confirmada",
            paciente: paciente,
            cita:     cita,
            extras:   "<p>Si necesitas cancelar o reprogramar, contáctanos con al menos 24 horas de antelación.</p>"
        );

        await SendAsync(paciente.Email, $"{paciente.Nombre} {paciente.Apellido}", subject, body, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task SendAppointmentReminderAsync(Cita cita, int horasAntes = 24, CancellationToken cancellationToken = default)
    {
        var paciente = cita.Paciente
            ?? throw new ArgumentException("La cita debe incluir el paciente.", nameof(cita));

        if (string.IsNullOrWhiteSpace(paciente.Email))
        {
            _logger.LogWarning("El paciente {PacienteId} no tiene email. Se omite recordatorio para cita {CitaId}.",
                paciente.Id, cita.Id);
            return;
        }

        var subject = $"⏰ Recordatorio: tienes una cita en {horasAntes} horas";
        var body = BuildAppointmentHtml(
            titulo:   $"Recordatorio – faltan {horasAntes} horas",
            paciente: paciente,
            cita:     cita,
            extras:   $"<p>Por favor, preséntate 10 minutos antes de tu cita.</p>"
        );

        await SendAsync(paciente.Email, $"{paciente.Nombre} {paciente.Apellido}", subject, body, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task SendAppointmentCancellationAsync(Cita cita, string? motivo = null, CancellationToken cancellationToken = default)
    {
        var paciente = cita.Paciente
            ?? throw new ArgumentException("La cita debe incluir el paciente.", nameof(cita));

        if (string.IsNullOrWhiteSpace(paciente.Email))
        {
            _logger.LogWarning("El paciente {PacienteId} no tiene email. Se omite notificación de cancelación para cita {CitaId}.",
                paciente.Id, cita.Id);
            return;
        }

        var motivoHtml = !string.IsNullOrWhiteSpace(motivo)
            ? $"<p><strong>Motivo:</strong> {motivo}</p>"
            : string.Empty;

        var subject = "❌ Tu cita ha sido cancelada";
        var body = BuildAppointmentHtml(
            titulo:   "Tu cita ha sido cancelada",
            paciente: paciente,
            cita:     cita,
            extras:   motivoHtml + "<p>Puedes contactarnos para reprogramarla cuando desees.</p>"
        );

        await SendAsync(paciente.Email, $"{paciente.Nombre} {paciente.Apellido}", subject, body, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task SendInvoiceAsync(Factura factura, CancellationToken cancellationToken = default)
    {
        var paciente = factura.Paciente
            ?? throw new ArgumentException("La factura debe incluir el paciente.", nameof(factura));

        if (string.IsNullOrWhiteSpace(paciente.Email))
        {
            _logger.LogWarning("El paciente {PacienteId} no tiene email. Se omite envío de factura {FacturaId}.",
                paciente.Id, factura.Id);
            return;
        }

        var subject = $"🧾 Factura #{factura.NumeroFactura} – {_settings.FromName}";
        var body = $"""
            <html><body style="font-family:sans-serif;max-width:600px;margin:auto">
              <h2 style="color:#1a56db">Detalle de tu Factura</h2>
              <p>Hola, <strong>{paciente.Nombre} {paciente.Apellido}</strong></p>
              <table style="width:100%;border-collapse:collapse">
                <tr><td style="padding:6px;border:1px solid #e5e7eb">Nº Factura</td>
                    <td style="padding:6px;border:1px solid #e5e7eb"><strong>{factura.NumeroFactura}</strong></td></tr>
                <tr><td style="padding:6px;border:1px solid #e5e7eb">Fecha</td>
                    <td style="padding:6px;border:1px solid #e5e7eb">{factura.FechaEmision:dd/MM/yyyy}</td></tr>
                <tr><td style="padding:6px;border:1px solid #e5e7eb">Subtotal</td>
                    <td style="padding:6px;border:1px solid #e5e7eb">S/{factura.Subtotal:N2}</td></tr>
                <tr><td style="padding:6px;border:1px solid #e5e7eb">Impuesto ({factura.PorcentajeImpuesto}%)</td>
                    <td style="padding:6px;border:1px solid #e5e7eb">S/{factura.Total - factura.Subtotal:N2}</td></tr>
                <tr><td style="padding:6px;border:1px solid #e5e7eb"><strong>Total</strong></td>
                    <td style="padding:6px;border:1px solid #e5e7eb"><strong>S/{factura.Total:N2}</strong></td></tr>
                <tr><td style="padding:6px;border:1px solid #e5e7eb">Estado</td>
                    <td style="padding:6px;border:1px solid #e5e7eb">{factura.Estado}</td></tr>
              </table>
              {BuildFooter()}
            </body></html>
            """;

        await SendAsync(paciente.Email, $"{paciente.Nombre} {paciente.Apellido}", subject, body, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task SendPaymentReceiptAsync(Pago pago, CancellationToken cancellationToken = default)
    {
        var factura = pago.Factura
            ?? throw new ArgumentException("El pago debe incluir la factura.", nameof(pago));

        var paciente = factura.Paciente
            ?? throw new ArgumentException("La factura del pago debe incluir el paciente.", nameof(pago));

        if (string.IsNullOrWhiteSpace(paciente.Email))
        {
            _logger.LogWarning("El paciente {PacienteId} no tiene email. Se omite recibo de pago {PagoId}.",
                paciente.Id, pago.Id);
            return;
        }

        var subject = $"💳 Recibo de pago – Factura #{factura.NumeroFactura}";
        var metodoPagoDescripcion = pago.MetodoPago switch
        {
            MetodoPago.Efectivo        => "Efectivo",
            MetodoPago.TarjetaCredito  => "Tarjeta de Crédito",
            MetodoPago.TarjetaDebito   => "Tarjeta de Débito",
            MetodoPago.Transferencia   => "Transferencia Bancaria",
            _                          => "Otro"
        };

        var body = $"""
            <html><body style="font-family:sans-serif;max-width:600px;margin:auto">
              <h2 style="color:#059669">✅ Pago Registrado Exitosamente</h2>
              <p>Hola, <strong>{paciente.Nombre} {paciente.Apellido}</strong></p>
              <p>Hemos registrado tu pago con los siguientes detalles:</p>
              <table style="width:100%;border-collapse:collapse">
                <tr><td style="padding:6px;border:1px solid #e5e7eb">Factura</td>
                    <td style="padding:6px;border:1px solid #e5e7eb">#{factura.NumeroFactura}</td></tr>
                <tr><td style="padding:6px;border:1px solid #e5e7eb">Fecha de pago</td>
                    <td style="padding:6px;border:1px solid #e5e7eb">{pago.FechaPago:dd/MM/yyyy HH:mm}</td></tr>
                <tr><td style="padding:6px;border:1px solid #e5e7eb">Monto pagado</td>
                    <td style="padding:6px;border:1px solid #e5e7eb"><strong>S/{pago.Monto:N2}</strong></td></tr>
                <tr><td style="padding:6px;border:1px solid #e5e7eb">Método</td>
                    <td style="padding:6px;border:1px solid #e5e7eb">{metodoPagoDescripcion}</td></tr>
                {(string.IsNullOrWhiteSpace(pago.Referencia) ? "" :
                  $"<tr><td style=\"padding:6px;border:1px solid #e5e7eb\">Referencia</td><td style=\"padding:6px;border:1px solid #e5e7eb\">{pago.Referencia}</td></tr>")}
              </table>
              {BuildFooter()}
            </body></html>
            """;

        await SendAsync(paciente.Email, $"{paciente.Nombre} {paciente.Apellido}", subject, body, cancellationToken);
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private async Task SendAsync(
        string toAddress,
        string toName,
        string subject,
        string htmlBody,
        CancellationToken cancellationToken)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAddress));
        message.To.Add(new MailboxAddress(toName, toAddress));
        message.Subject = subject;

        var bodyBuilder = new BodyBuilder { HtmlBody = htmlBody };
        message.Body = bodyBuilder.ToMessageBody();

        try
        {
            using var client = new SmtpClient();
            var secureSocketOption = _settings.UseSsl
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTlsWhenAvailable;

            await client.ConnectAsync(_settings.Host, _settings.Port, secureSocketOption, cancellationToken);
            await client.AuthenticateAsync(_settings.Username, _settings.Password, cancellationToken);
            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(quit: true, cancellationToken);

            _logger.LogInformation("Email enviado a {To} | Asunto: {Subject}", toAddress, subject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al enviar email a {To} | Asunto: {Subject}", toAddress, subject);
            throw;
        }
    }

    private static string BuildAppointmentHtml(
        string titulo,
        Paciente paciente,
        Cita cita,
        string extras)
    {
        return $"""
            <html><body style="font-family:sans-serif;max-width:600px;margin:auto">
              <h2 style="color:#1a56db">{titulo}</h2>
              <p>Hola, <strong>{paciente.Nombre} {paciente.Apellido}</strong></p>
              <table style="width:100%;border-collapse:collapse">
                <tr><td style="padding:6px;border:1px solid #e5e7eb">Fecha y hora</td>
                    <td style="padding:6px;border:1px solid #e5e7eb">
                        {cita.FechaHora:dddd dd 'de' MMMM 'de' yyyy, HH:mm}</td></tr>
                <tr><td style="padding:6px;border:1px solid #e5e7eb">Servicio</td>
                    <td style="padding:6px;border:1px solid #e5e7eb">
                        {cita.Servicio?.Nombre ?? "—"}</td></tr>
                <tr><td style="padding:6px;border:1px solid #e5e7eb">Estado</td>
                    <td style="padding:6px;border:1px solid #e5e7eb">{cita.Estado}</td></tr>
              </table>
              {extras}
              {BuildFooter()}
            </body></html>
            """;
    }

    private static string BuildFooter() =>
        """
        <hr style="margin-top:24px;border:none;border-top:1px solid #e5e7eb"/>
        <p style="font-size:12px;color:#6b7280">
          Este correo fue generado automáticamente por el sistema de Clínica Dental.
          Por favor no respondas directamente a este mensaje.
        </p>
        """;
}
