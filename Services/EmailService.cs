using System.Net;
using System.Net.Mail;
using NicoTik.Models;

namespace NicoTik.Services
{
    public interface IEmailService
    {
        Task TrimiteEmailOfertaAsync(string numeClient, string email, string telefon, string detalii);
        Task TrimiteEmailContactAsync(string numeClient, string email, string mesaj);
        Task TrimiteEmailComandaAsync(Comanda comanda);  
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        private SmtpClient CreeazaSmtpClient()
        {
            var smtp = new SmtpClient
            {
                Host = _config["Email:SmtpHost"] ?? "smtp.gmail.com",
                Port = int.Parse(_config["Email:SmtpPort"] ?? "587"),
                EnableSsl = true,
                Credentials = new NetworkCredential(
                    _config["Email:Username"],
                    _config["Email:Password"]
                )
            };
            return smtp;
        }

        
        public async Task TrimiteEmailOfertaAsync(string numeClient, string email, string telefon, string detalii)
        {
            try
            {
                var from = _config["Email:Username"] ?? "noreply@nicotik.ro";
                var to = _config["Email:OfertaDestinatar"] ?? "office@nicotik.ro";

                var mesaj = new MailMessage
                {
                    From = new MailAddress(from, "NicoTik Website"),
                    Subject = $"[NicoTik] Cerere oferta noua — {numeClient}",
                    IsBodyHtml = true,
                    Body = $@"
                        <div style='font-family: Arial, sans-serif; max-width: 600px;'>
                            <div style='background: #1a1a2e; padding: 20px; border-radius: 8px 8px 0 0;'>
                                <h2 style='color: #e8a000; margin: 0;'>NicoTik — Cerere Oferta Noua</h2>
                            </div>
                            <div style='background: #f9f9f9; padding: 24px; border-radius: 0 0 8px 8px; border: 1px solid #eee;'>
                                <p><strong>Client:</strong> {numeClient}</p>
                                <p><strong>Email:</strong> <a href='mailto:{email}'>{email}</a></p>
                                <p><strong>Telefon:</strong> <a href='tel:{telefon}'>{telefon}</a></p>
                                <hr/>
                                <p><strong>Detalii cerere:</strong></p>
                                <p style='background: #fff; padding: 12px; border-radius: 6px; border: 1px solid #ddd;'>{detalii}</p>
                                <p style='color: #888; font-size: 12px; margin-top: 20px;'>
                                    Cerere trimisa la {DateTime.Now:dd.MM.yyyy HH:mm}
                                </p>
                            </div>
                        </div>"
                };

                mesaj.To.Add(to);
                using var smtp = CreeazaSmtpClient();
                await smtp.SendMailAsync(mesaj);
                _logger.LogInformation("Email oferta trimis pentru {Nume}", numeClient);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la trimiterea emailului de oferta");
            }
        }

        
        public async Task TrimiteEmailContactAsync(string numeClient, string email, string mesajText)
        {
            try
            {
                var from = _config["Email:Username"] ?? "noreply@nicotik.ro";
                var to = _config["Email:OfertaDestinatar"] ?? "office@nicotik.ro";

                var mesaj = new MailMessage
                {
                    From = new MailAddress(from, "NicoTik Website"),
                    Subject = $"[NicoTik] Mesaj de contact — {numeClient}",
                    IsBodyHtml = true,
                    Body = $@"
                        <div style='font-family: Arial, sans-serif; max-width: 600px;'>
                            <div style='background: #1a1a2e; padding: 20px; border-radius: 8px 8px 0 0;'>
                                <h2 style='color: #e8a000; margin: 0;'>NicoTik — Mesaj Contact</h2>
                            </div>
                            <div style='background: #f9f9f9; padding: 24px; border-radius: 0 0 8px 8px; border: 1px solid #eee;'>
                                <p><strong>De la:</strong> {numeClient} ({email})</p>
                                <p><strong>Mesaj:</strong></p>
                                <p style='background: #fff; padding: 12px; border-radius: 6px; border: 1px solid #ddd;'>{mesajText}</p>
                            </div>
                        </div>"
                };

                mesaj.To.Add(to);
                using var smtp = CreeazaSmtpClient();
                await smtp.SendMailAsync(mesaj);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la trimiterea emailului de contact");
            }
        }

      
        public async Task TrimiteEmailComandaAsync(Comanda comanda)
        {
            try
            {
                var from = _config["Email:Username"] ?? "noreply@nicotik.ro";
                var to = _config["Email:OfertaDestinatar"] ?? "office@nicotik.ro";

               
                var liniiHtml = "";
                foreach (var linie in comanda.LiniiComanda)
                {
                    var numeProdus = linie.Produs?.Nume ?? "Produs";
                    var um = linie.Produs?.UnitateMasura ?? "";
                    var totalLinie = linie.PretUnitar * linie.Cantitate;
                    liniiHtml += $@"
                        <tr>
                            <td style='padding: 8px 12px; border-bottom: 1px solid #eee;'>{numeProdus}</td>
                            <td style='padding: 8px 12px; border-bottom: 1px solid #eee; text-align:center;'>{linie.Cantitate} {um}</td>
                            <td style='padding: 8px 12px; border-bottom: 1px solid #eee; text-align:right;'>{linie.PretUnitar:N2} lei</td>
                            <td style='padding: 8px 12px; border-bottom: 1px solid #eee; text-align:right; font-weight:bold;'>{totalLinie:N2} lei</td>
                        </tr>";
                }

                var observatiiHtml = string.IsNullOrEmpty(comanda.Observatii)
                    ? ""
                    : $"<p><strong>Observatii client:</strong><br/><em>{comanda.Observatii}</em></p><hr/>";

                var body = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 650px;'>

                        <!-- Header -->
                        <div style='background: #1a1a2e; padding: 20px 24px; border-radius: 8px 8px 0 0;'>
                            <h2 style='color: #e8a020; margin: 0; font-size: 20px;'>NicoTik — Comanda Noua #<strong>{comanda.Id}</strong></h2>
                            <p style='color: #aaa; margin: 4px 0 0; font-size: 13px;'>{comanda.DataComanda:dd.MM.yyyy HH:mm}</p>
                        </div>

                        <!-- Body -->
                        <div style='background: #f9f9f9; padding: 24px; border: 1px solid #eee; border-top: none; border-radius: 0 0 8px 8px;'>

                            <!-- Date client -->
                            <h3 style='margin: 0 0 12px; font-size: 15px; color: #333;'>Date client</h3>
                            <table style='width:100%; border-collapse:collapse; margin-bottom:20px;'>
                                <tr>
                                    <td style='padding:4px 0; color:#555; width:140px;'>Nume:</td>
                                    <td style='padding:4px 0; font-weight:bold;'>{comanda.NumeClient}</td>
                                </tr>
                                <tr>
                                    <td style='padding:4px 0; color:#555;'>Telefon:</td>
                                    <td style='padding:4px 0;'><a href='tel:{comanda.Telefon}' style='color:#1a1a2e;'>{comanda.Telefon}</a></td>
                                </tr>
                                <tr>
                                    <td style='padding:4px 0; color:#555;'>Email:</td>
                                    <td style='padding:4px 0;'><a href='mailto:{comanda.Email}' style='color:#1a1a2e;'>{comanda.Email}</a></td>
                                </tr>
                                <tr>
                                    <td style='padding:4px 0; color:#555;'>Adresa livrare:</td>
                                    <td style='padding:4px 0;'>{comanda.Adresa}, {comanda.Localitate}, jud. {comanda.Judet} {comanda.CodPostal}</td>
                                </tr>
                            </table>

                            {observatiiHtml}

                            <!-- Produse comandate -->
                            <h3 style='margin: 0 0 12px; font-size: 15px; color: #333;'>Produse comandate</h3>
                            <table style='width:100%; border-collapse:collapse; background:#fff; border-radius:6px; overflow:hidden; border: 1px solid #eee;'>
                                <thead>
                                    <tr style='background:#1a1a2e; color:white;'>
                                        <th style='padding: 10px 12px; text-align:left; font-size:13px;'>Produs</th>
                                        <th style='padding: 10px 12px; text-align:center; font-size:13px;'>Cantitate</th>
                                        <th style='padding: 10px 12px; text-align:right; font-size:13px;'>Pret/UM</th>
                                        <th style='padding: 10px 12px; text-align:right; font-size:13px;'>Total</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    {liniiHtml}
                                </tbody>
                                <tfoot>
                                    <tr style='background:#f0f0f0;'>
                                        <td colspan='3' style='padding: 10px 12px; font-weight:bold; text-align:right;'>TOTAL COMANDA:</td>
                                        <td style='padding: 10px 12px; font-weight:bold; font-size:16px; color:#e8a020; text-align:right;'>{comanda.Total:N2} lei</td>
                                    </tr>
                                </tfoot>
                            </table>

                            <p style='color: #888; font-size: 12px; margin-top: 20px;'>
                                Comanda a fost inregistrata automat la {comanda.DataComanda:dd.MM.yyyy HH:mm}.
                                Puteti vedea toate comenzile in panoul de administrare.
                            </p>
                        </div>
                    </div>";

                var mesaj = new MailMessage
                {
                    From = new MailAddress(from, "NicoTik Magazin"),
                    Subject = $"[NicoTik] Comanda noua #{comanda.Id} — {comanda.NumeClient} ({comanda.Total:N2} lei)",
                    IsBodyHtml = true,
                    Body = body
                };

                mesaj.To.Add(to);
                using var smtp = CreeazaSmtpClient();
                await smtp.SendMailAsync(mesaj);
                _logger.LogInformation("Email comanda #{Id} trimis pentru {Nume}", comanda.Id, comanda.NumeClient);
            }
            catch (Exception ex)
            {
                
                _logger.LogError(ex, "Eroare la trimiterea emailului pentru comanda #{Id}", comanda.Id);
            }
        }
    }
}
