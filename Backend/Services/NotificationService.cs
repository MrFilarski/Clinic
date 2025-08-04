using Clinic.Core;
using System.Net;
using System.Net.Mail;

namespace Clinic.Data.Services
{
    /// <summary>
    /// Service responsible for handling email notifications
    /// </summary>
    public interface INotificationService
    {
        Task SendAppointmentConfirmationAsync(string email, Appointment appointment);
        Task SendAppointmentReminderAsync(string email, Appointment appointment);
        Task SendAppointmentCancellationAsync(string email, Appointment appointment);
        Task SendPasswordResetAsync(string email, string resetToken);
    }

    /// <summary>
    /// Email notification service implementation
    /// </summary>
    public class EmailNotificationService : INotificationService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailNotificationService> _logger;

        public EmailNotificationService(
            IConfiguration configuration,
            ILogger<EmailNotificationService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendAppointmentConfirmationAsync(string email, Appointment appointment)
        {
            var subject = "Potwierdzenie wizyty - Clinic";
            var body = $@"
                <h2>Potwierdzenie wizyty</h2>
                <p>Witaj!</p>
                <p>Twoja wizyta została zarezerwowana:</p>
                <ul>
                    <li><strong>Data:</strong> {appointment.DateTime:dd.MM.yyyy HH:mm}</li>
                    <li><strong>Lekarz:</strong> {appointment.Doctor?.Person?.FirstName} {appointment.Doctor?.Person?.LastName}</li>
                    <li><strong>Specjalizacja:</strong> {appointment.Doctor?.Specialization}</li>
                </ul>
                <p>Prosimy o punktualne przybycie 15 minut przed wizytą.</p>
                <p>Pozdrawiamy,<br/>Zespół Clinic</p>
            ";

            await SendEmailAsync(email, subject, body);
            
            _logger.LogInformation("Appointment confirmation sent to {Email} for appointment {AppointmentId}", 
                email, appointment.Id);
        }

        public async Task SendAppointmentReminderAsync(string email, Appointment appointment)
        {
            var subject = "Przypomnienie o wizycie - Clinic";
            var body = $@"
                <h2>Przypomnienie o wizycie</h2>
                <p>Witaj!</p>
                <p>Przypominamy o Twojej wizycie jutro:</p>
                <ul>
                    <li><strong>Data:</strong> {appointment.DateTime:dd.MM.yyyy HH:mm}</li>
                    <li><strong>Lekarz:</strong> {appointment.Doctor?.Person?.FirstName} {appointment.Doctor?.Person?.LastName}</li>
                    <li><strong>Adres:</strong> ul. Medyczna 1, 00-001 Warszawa</li>
                </ul>
                <p>W przypadku konieczności odwołania wizyty, prosimy o kontakt minimum 24h wcześniej.</p>
                <p>Pozdrawiamy,<br/>Zespół Clinic</p>
            ";

            await SendEmailAsync(email, subject, body);
            
            _logger.LogInformation("Appointment reminder sent to {Email} for appointment {AppointmentId}", 
                email, appointment.Id);
        }

        public async Task SendAppointmentCancellationAsync(string email, Appointment appointment)
        {
            var subject = "Odwołanie wizyty - Clinic";
            var body = $@"
                <h2>Odwołanie wizyty</h2>
                <p>Witaj!</p>
                <p>Informujemy, że Twoja wizyta została odwołana:</p>
                <ul>
                    <li><strong>Data:</strong> {appointment.DateTime:dd.MM.yyyy HH:mm}</li>
                    <li><strong>Lekarz:</strong> {appointment.Doctor?.Person?.FirstName} {appointment.Doctor?.Person?.LastName}</li>
                </ul>
                <p>Zachęcamy do umówienia nowej wizyty przez nasz system online lub telefonicznie.</p>
                <p>Przepraszamy za niedogodności.</p>
                <p>Pozdrawiamy,<br/>Zespół Clinic</p>
            ";

            await SendEmailAsync(email, subject, body);
            
            _logger.LogInformation("Appointment cancellation sent to {Email} for appointment {AppointmentId}", 
                email, appointment.Id);
        }

        public async Task SendPasswordResetAsync(string email, string resetToken)
        {
            var resetUrl = $"{_configuration["AppSettings:BaseUrl"]}/reset-password?token={resetToken}";
            var subject = "Reset hasła - Clinic";
            var body = $@"
                <h2>Reset hasła</h2>
                <p>Witaj!</p>
                <p>Otrzymaliśmy prośbę o reset hasła dla Twojego konta.</p>
                <p>Aby zresetować hasło, kliknij w poniższy link:</p>
                <a href='{resetUrl}' style='background-color: #007bff; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px;'>
                    Resetuj hasło
                </a>
                <p>Link jest ważny przez 24 godziny.</p>
                <p>Jeśli nie prosiłeś o reset hasła, zignoruj tę wiadomość.</p>
                <p>Pozdrawiamy,<br/>Zespół Clinic</p>
            ";

            await SendEmailAsync(email, subject, body);
            
            _logger.LogInformation("Password reset email sent to {Email}", email);
        }

        private async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var smtpHost = _configuration["EmailSettings:SmtpHost"];
                var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"]);
                var fromEmail = _configuration["EmailSettings:FromEmail"];
                var fromPassword = _configuration["EmailSettings:FromPassword"];

                using var smtpClient = new SmtpClient(smtpHost)
                {
                    Port = smtpPort,
                    Credentials = new NetworkCredential(fromEmail, fromPassword),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail, "Clinic - System Medyczny"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                };

                mailMessage.To.Add(toEmail);

                await smtpClient.SendMailAsync(mailMessage);
                
                _logger.LogInformation("Email sent successfully to {Email} with subject: {Subject}", 
                    toEmail, subject);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email} with subject: {Subject}", 
                    toEmail, subject);
                throw;
            }
        }
    }
}
