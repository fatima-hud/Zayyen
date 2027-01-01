
using MailKit;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Zayyen.Core.Helping;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace Zayyen.Application.Services.Emails
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly IUserRepository _userRepository;
        private readonly UserManager<User> _userManager;

        public EmailService(IOptions<EmailSettings> emailSettings, IUserRepository userRepository, UserManager<User> userManager)
        {
            _emailSettings = emailSettings.Value;
            _userRepository = userRepository;
            _userManager = userManager;
        }

        public async Task<bool> SendEmailAsync(string emailAddress, string subject, string htmlMessage, CancellationToken cancellationToken)
        {
            try
            {
                var email = new MimeMessage();

                email.Sender = MailboxAddress.Parse(_emailSettings.Email);

                email.From.Add(
                    new MailboxAddress("موضة", _emailSettings.Email));

                email.To.Add(MailboxAddress.Parse(emailAddress));

                email.Subject = subject;

                var builder = new BodyBuilder
                {
                    HtmlBody = htmlMessage
                };

                email.Body = builder.ToMessageBody();
                email.Body.ContentType.Charset = "UTF-8";

                using var smtp = new SmtpClient();

                smtp.Timeout = 10000;

                await smtp.ConnectAsync(
                    _emailSettings.Host,
                    _emailSettings.Port,
                    SecureSocketOptions.SslOnConnect);

                await smtp.AuthenticateAsync(
                    _emailSettings.Email,
                    _emailSettings.Password);

                await smtp.SendAsync(email, cancellationToken);

                await smtp.DisconnectAsync(true, cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("========== SMTP ERROR ==========");
                Console.WriteLine(ex.ToString());
                Console.WriteLine("================================");

                return false;
            }
        }

        public async Task<Result> ConfirmEmailAsync(ConfirmEmailRequest request, CancellationToken cancellationToken)

        {

            var user = await _userRepository.GetActiveUserByEmailAsync(request.Email, cancellationToken);

            if (user == null || user.IsDeleted)
                return Result.NotFound("مستخدم غير موجود");

            if (user.EmailConfirmed)
                return Result.BadRequest("الإيميل مؤكد");

            if (request.Code.Length != 6)
                return Result.BadRequest("الكود يجب أن يكون بطول 6");

            if (user.ResetPasswordCode != request.Code ||
                user.ResetPasswordCodeExpiry < DateTime.UtcNow)
            {
                return Result.BadRequest("فشلت عملية تأكيد الإيميل");
            }

            user.EmailConfirmed = true;

            await _userManager.UpdateAsync(user);

            return Result.Success();
        }

        public async Task<string?> CreateOtp(string Email, CancellationToken cancellationToken)
        {
            try
            {
                const string chars = "0123456789";

                var random = new Random();

                var randomNumber = new string(
                    Enumerable.Repeat(chars, 6)
                        .Select(s => s[random.Next(s.Length)])
                        .ToArray());

                var htmlMessage = $@"
<!DOCTYPE html>
<html lang=""ar"" dir=""rtl"">
<head>
    <meta charset=""UTF-8"">
    <title>تأكيد البريد الإلكتروني</title>
</head>

<body style=""font-family:Arial,sans-serif;background-color:#f5f5f5;padding:30px;"">

<div style=""max-width:500px;margin:auto;background:white;padding:30px;border-radius:10px;"">

    <h2 style=""text-align:center;"">تأكيد البريد الإلكتروني</h2>

    <p>مرحبًا،</p>

    <p>
        لقد طلبت إنشاء حساب في <strong>موضة</strong>.
        استخدم رمز التحقق التالي لتأكيد بريدك الإلكتروني:
    </p>

    <div style=""text-align:center;margin:30px 0;"">
        <span style=""
            display:inline-block;
            font-size:32px;
            font-weight:bold;
            letter-spacing:8px;
            padding:15px 25px;
            background:#f0f0f0;
            border-radius:8px;"">
            {randomNumber}
        </span>
    </div>

    <p>
        هذا الرمز مخصص لتأكيد حسابك، ولا تشاركه مع أي شخص.
    </p>

    <p>
        إذا لم تكن أنت من طلب إنشاء الحساب، يمكنك تجاهل هذه الرسالة.
    </p>

    <hr>

    <p style=""text-align:center;color:#777;"">
        فريق موضة
    </p>

</div>

</body>
</html>";

                Console.WriteLine("Before SEND EMAIL");

                var res = await SendEmailAsync(
                    Email,
                    "أكد بريدك الإلكتروني",
                    htmlMessage,
                    cancellationToken);

                Console.WriteLine("AFTER SEND EMAIL");

                if (!res)
                    return null;

                return randomNumber;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return null;
            }
        }

        public async Task<Result> ResendOtpCodeAsync(ResendOtpRequest request, CancellationToken cancellationToken)
        {
            try
            {


                var user = await _userManager.FindByEmailAsync(request.Email);


                if (user == null)
                    return Result.BadRequest("إدخال خاطئ");

                var code = await CreateOtp(request.Email, cancellationToken);

                if (code == null)
                    return Result.BadRequest("فشل في إرسال تأكيد الإيميل");

                await using var trans = await _userRepository.BeginTransactionAsync();
                try
                {
                    if (!await _userRepository.AddCodeAsync(
                        user.Id, code))
                    {
                        await trans.RollbackAsync();

                        return Result.BadRequest("");
                    }

                    await trans.CommitAsync();

                    return Result.Success();
                }
                catch
                {
                    await trans.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                // Log exception here

                return Result.Failure(
                    "خطأ داخلي",
                    failureType: ResultFailureType.InternalError);
            }
        }
    }
}
