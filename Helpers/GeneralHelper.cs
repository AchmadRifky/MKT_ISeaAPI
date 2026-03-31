using ISeaAPI.Models;
using System.Net.Mail;

namespace ISeaAPI.Helpers
{
    public class GeneralHelper
    {
        public static SimpleResult ReturnValidation(SimpleResult parResult, string parValidationMessage)
        {
            parResult.Success = false;
            parResult.FlagValidation = true;
            parResult.Messages.Add(parValidationMessage.Trim());
            return parResult;
        }

        public static string SaveBase64Image(string base64Data, string folderPath, string fileNameWithExtension)
        {
            try
            {
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                byte[] imageBytes = Convert.FromBase64String(base64Data);
                var filePath = Path.Combine(folderPath, $"{fileNameWithExtension}");
                File.WriteAllBytes(filePath, imageBytes);
                return "";
            }
            catch (Exception ex)
            {
                return "Gagal menyimpan gambar: " + ex.Message;
            }
        }

        public static string ImageToBase64(string imagePath)
        {
            try
            {
                byte[] imageBytes = File.ReadAllBytes(imagePath);
                string base64String = Convert.ToBase64String(imageBytes);
                return base64String;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        public static void SendEmail(string strTo, string strCC, string strBCC, string strSubject, string strBody)
        {
            MailMessage objEmail = new MailMessage();
            objEmail.To.Add(strTo);
            objEmail.From = new MailAddress("<noreply@indocement.co.id>");
            if (!string.IsNullOrEmpty(strCC))
                objEmail.CC.Add(strCC);
            if (!string.IsNullOrEmpty(strBCC))
                objEmail.Bcc.Add(strBCC);
            objEmail.Subject = strSubject;
            objEmail.IsBodyHtml = true;
            objEmail.Body = strBody;
            SmtpClient smtp = new SmtpClient(SysConfig.SMTPServer, int.Parse(SysConfig.SMTPPort));
            if (objEmail.To.Count > 0)
            {
                smtp.Send(objEmail);
                objEmail.Dispose();
            }

        }
    }
}
