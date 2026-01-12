using System;
using System.Net.Mail;

public static class EmailHelper
{
    public static void SendNotification(string toEmail, string subject, string body)
    {
        try
        {
            MailMessage mail = new MailMessage();
            mail.To.Add(toEmail);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient(); // Takes settings from Web.config automatically
            smtp.Send(mail);
        }
        catch (Exception ex)
        {
            // Log error (e.g., System.Diagnostics.Debug.WriteLine(ex.Message);)
        }
    }
}