using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace EstudeiPassei.Api.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task EnviarEmailAsync(string para, string assunto, string corpo)
    {
        var settings = _configuration.GetSection("EmailSettings");
        var host = settings["SmtpServer"] ?? throw new InvalidOperationException("Servidor SMTP não configurado.");
        var portStr = settings["Port"] ?? "587";
        var porta = int.Parse(portStr);
        var sslStr = settings["EnableSsl"] ?? "true";
        var ssl = bool.Parse(sslStr);
        var username = settings["Username"] ?? "";
        var password = settings["Password"] ?? "";
        var fromEmail = settings["FromEmail"] ?? "nao-responda@EstudeiPassei.com";
        var fromName = settings["FromName"] ?? "Equipe EstudeiPassei";

        using var client = new SmtpClient(host, porta)
        {
            Credentials = new NetworkCredential(username, password),
            EnableSsl = ssl
        };

        var mensagem = new MailMessage
        {
            From = new MailAddress(fromEmail, fromName),
            Subject = assunto,
            Body = corpo,
            IsBodyHtml = true
        };

        mensagem.To.Add(para);

        await client.SendMailAsync(mensagem);
    }
}
