using MailKit.Net.Smtp;
using MimeKit;

namespace AgricultureMarketplace.Infrastructure.Services;

public class EmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendVerificationCodeAsync(
        string toEmail,
        string code)
    {
        var email = new MimeMessage();

        email.From.Add(
            MailboxAddress.Parse(
                _config["EmailSettings:Email"]
            )
        );

        email.To.Add(
            MailboxAddress.Parse(toEmail)
        );

        email.Subject =
            "Email Verification Code";

        email.Body =
            new TextPart("html")
            {
                Text = $@"
                <div style='
                    font-family:Cairo;
                    padding:30px;
                    text-align:center'>

                    <h2>
                        Verification Code
                    </h2>

                    <div style='
                        font-size:40px;
                        font-weight:bold;
                        color:#16a34a;
                        margin:20px 0'>
                        {code}
                    </div>

                    <p>
                        This code expires in 10 minutes
                    </p>

                </div>"
            };

        using var smtp =
            new SmtpClient();

        await smtp.ConnectAsync(
            _config["EmailSettings:Host"],
            int.Parse(
                _config["EmailSettings:Port"]!
            ),
            MailKit.Security.SecureSocketOptions.StartTls
        );

        await smtp.AuthenticateAsync(
            _config["EmailSettings:Email"],
            _config["EmailSettings:Password"]
        );

        await smtp.SendAsync(email);

        await smtp.DisconnectAsync(true);
    }
}