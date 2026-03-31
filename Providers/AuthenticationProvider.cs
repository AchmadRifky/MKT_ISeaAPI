using ISeaAPI.Helpers;
using ISeaAPI.Models;
using ISeaAPI.Security;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.Data.SqlClient;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Numerics;
using System.Security.Cryptography.Xml;
using System.Web;

namespace ISeaAPI.Providers
{
    public class AuthenticationProvider
    {
        private AuthenticationModel token = new AuthenticationModel();
        public AuthenticationProvider(AuthenticationModel token)
        {
            this.token = token;
        }

        private SimpleResult result = new SimpleResult() { Success = true };
        List<DBHelper.Parameter> sqlParameters = new List<DBHelper.Parameter>();
        List<Dictionary<String, String>> sqlResults = new List<Dictionary<String, String>>();
        List<Dictionary<String, String>> sqlResults_ = new List<Dictionary<String, String>>();
        private string strSQL = "";

        public SimpleResult login(ref AuthenticationModel userData)
        {
            sqlParameters.Clear();
            sqlParameters.Add(new DBHelper.Parameter("@parUserID", userData.userID, SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@parEmail", userData.email, SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@parReferenceID", "ISEA", SqlDbType.VarChar));

            strSQL = "SELECT ReferenceValue FROM CorporateGroupISea.dbo.Reference WHERE ReferenceID = @parReferenceID AND ReferenceCode1 = 'APK' AND STATUS = '1'";
            result = DBHelper.ReadAllRows(ref sqlResults, strSQL, sqlParameters);
            if (!result.Success) return result;
            if (sqlResults.Count > 0)
            {
                if (int.Parse(sqlResults[0]["ReferenceValue"].Replace(".", "")) > int.Parse(userData.version.Replace(".", "")))
                {
                    GeneralHelper.ReturnValidation(result, "Versi aplikasi anda sudah tidak diizinkan, harap update aplikasi ISea ke " + sqlResults[0]["ReferenceValue"]);
                    return result;
                }

                userData.version = sqlResults[0]["ReferenceValue"];


            }

            strSQL = "SELECT ReferenceValue FROM CorporateGroupISea.dbo.Reference WHERE ReferenceID = @parReferenceID AND ReferenceCode1 = 'SessionExp' AND Status = '1'";
            result = DBHelper.ReadAllRows(ref sqlResults, strSQL, sqlParameters);
            if (!result.Success) return result;
            if (sqlResults.Count > 0)
            {
                userData.SessionExp = sqlResults[0]["ReferenceValue"];

            }

            strSQL = "SELECT * FROM CorporateGroupISea.dbo.[UserInternet] WHERE email=@parEmail AND FORMAT(GETDATE(),'yyyyMMdd') >= EffectiveDate AND FORMAT(GETDATE(),'yyyyMMdd')<ExpiredDate";
            result = DBHelper.ReadAllRows(ref sqlResults, strSQL, sqlParameters);
            if (!result.Success)
                return result;
            if (sqlResults.Count > 0)
            {
                var Password = sqlResults[0]["Password"];
                var isValidPwd = PasswordGenerator.VerifyPassword(userData.password, Password);
                if (!isValidPwd)
                {
                    GeneralHelper.ReturnValidation(result, "Password anda tidak valid");
                    return result;
                }

                userData.Name = sqlResults[0]["Name"];
                userData.CompanyCode = sqlResults[0]["CompanyCode"];
                userData.userID = sqlResults[0]["UserID"];
                userData.phoneNo = sqlResults[0]["PhoneNo"];
                userData.RoleID = sqlResults[0]["RoleID"];

                userData.token = JWTManager.GenerateToken(userData);


                if (DateTime.Now.ToString("yyyyMMdd").CompareTo(sqlResults[0]["PasswordExpiredDate"]) >= 0 && !string.IsNullOrEmpty(sqlResults[0]["PasswordExpiredDate"]))
                {
                    userData.forceChangedPassword = "1";
                }

                if (userData.deviceId.Trim() == sqlResults[0]["LastDeviceID"].Trim())
                    userData.isVerifyDevice = "1";

                if (!string.IsNullOrEmpty(sqlResults[0]["ProfilePhoto"]))
                {
                    userData.ProfilePhotoName = sqlResults[0]["ProfilePhoto"];
                    var imagePath = Path.Combine(SysConfig.DataUpload,"ISEA", sqlResults[0]["ProfilePhoto"].ToString());
                    userData.ProfilePhotoBase64 = GeneralHelper.ImageToBase64(imagePath);
                }
            }
            else
            {
                GeneralHelper.ReturnValidation(result, "User ID tidak terdaftar");
                return result;
            }

            var querie = new List<string>();
            strSQL = @"UPDATE CorporateGroupISea.dbo.UserInternet SET LastLogin=GETDATE()
                       WHERE UserID=@parUserID AND FORMAT(GETDATE(),'yyyyMMdd') >= EffectiveDate AND FORMAT(GETDATE(),'yyyyMMdd')<ExpiredDate";
            querie.Add(strSQL);
            result = DBHelper.ExecuteNonQuery(querie, sqlParameters);

            return result;
        }
        public SimpleResult GetOneTimePassword(string userId, string resend, string deviceID, string NumberOfResend)
        {
            sqlParameters.Clear();
            sqlParameters.Add(new DBHelper.Parameter("@ApplicationPriority", "2", SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@ApplicationCode", "ITP-MOBILE", SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@ModemCode", "02", SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@UserID", userId, SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@Resend", resend, SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@DeviceID", deviceID, SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@parcompanyCode", "ITP", SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@applicationId", "101", SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@NumberOfResend", NumberOfResend, SqlDbType.Int));
            strSQL = @"EXEC CorporateGroupISea.dbo.usp_GenerateOTPCode
                    @parApplicationPriority = @ApplicationPriority, @parApplicationCode = @ApplicationCode, @parModemCode = @ModemCode, @parPanel = 'isea_web_service', @parCreator = 'SYSTEM',
                    @parUser = @UserID, @parMobileNo = '', @parDeviceID =@DeviceID, @parLength = 6, @parResend = @Resend, @companyCode = @parcompanyCode, @parApplicationID = @ApplicationID, @parNumberOfResend=@NumberOfResend";
            result = DBHelper.ReadAllRows(ref sqlResults, strSQL, sqlParameters);
            if (!result.Success)
                return result;
            if (sqlResults.Count > 0)
            {
                result.tmpMessage = sqlResults[0]["Message"];
            }
            return result;
        }
        public SimpleResult ValidateOneTimePassword(string userId, string otpCode, string deviceID)
        {
            sqlParameters.Clear();
            sqlParameters.Add(new DBHelper.Parameter("@companyCode", "ITP", SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@UserID", userId, SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@ApplicationPriority", "2", SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@ApplicationCode", "ITP-MOBILE", SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@applicationId", "101", SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@phoneNo", "", SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@ModemCode", "02", SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@MaxTry", "3", SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@DeviceID", deviceID, SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@Code", otpCode, SqlDbType.VarChar));
            string message = "";

            strSQL = @"EXEC CorporateGroupISea.dbo.usp_ValidateOtpCode
                    @companyCode = @companyCode, @parApplicationPriority = @ApplicationPriority, @parApplicationCode = @ApplicationCode, @parModemCode = @ModemCode, @parCreator = 'SYSTEM',
                    @parUser = @UserID, @parMobileNo = @phoneNo, @parDeviceID = @DeviceID, @parCode = @Code, @parMaxTry = @MaxTry, @parApplicationID = @applicationId";
            result = DBHelper.ReadAllRows(ref sqlResults, strSQL, sqlParameters);
            if (!result.Success)
                return result;
            if (sqlResults.Count > 0)
            {
                message = sqlResults[0]["Message"];
            }

            if (message.Trim() == "") //OTP Valid 
            {
                var query = new List<string>();
                strSQL = @"UPDATE [CorporateGroupISea].dbo.[UserInternet] SET LastDeviceID = @DeviceID WHERE userID = @UserID  AND EffectiveDate >= FORMAT(GETDATE(),'yyyyMMdd') AND FORMAT(GETDATE(),'yyyyMMdd')<ExpiredDate";
                query.Add(strSQL);
                result = DBHelper.ExecuteNonQuery(query, sqlParameters);
            }
            else
            {
                result.tmpMessage = message;
            }
            return result;
        }
        public SimpleResult ResetPassword(ref AuthenticationModel userData, SqlCommand parSqlCommand)
        {
            sqlParameters.Clear();
            sqlParameters.Add(new DBHelper.Parameter("@parUserID", userData.userID, SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@pardeviceId", userData.deviceId, SqlDbType.VarChar));

            string NewPwdPlaint = PasswordGenerator.GenerateRandomPassword(8);
            string NewPwdEncript = PasswordGenerator.HashPassword(NewPwdPlaint);

            strSQL = "SELECT * FROM CorporateGroupISea.dbo.UserInternet A WHERE A.UserID = @parUserID AND FORMAT(GETDATE(),'yyyyMMdd') >= EffectiveDate AND FORMAT(GETDATE(),'yyyyMMdd')<ExpiredDate";
            result = DBHelper.ReadAllRows_CommonCommand(parSqlCommand, ref sqlResults, strSQL, sqlParameters);
            if (!result.Success)
                return result;
            if (sqlResults.Count > 0)
            {
                strSQL = @"UPDATE A SET A.[Password] = '" + NewPwdEncript + @"', LastDeviceID=@pardeviceId,  A.UpdateBy = 'SYSTEM', A.UpdateDate = FORMAT(GETDATE(), 'yyyyMMddHHmmss'), PasswordExpiredDate=FORMAT(DATEADD(MONTH, " + SysConfig.ExpiredUserPwdMonth + @",GETDATE()),'yyyyMMdd'),
                           A.UpdatePanel = 'ISea-API' 
                           FROM CorporateGroupISea.dbo.UserInternet A WHERE A.UserID = @parUserID AND FORMAT(GETDATE(),'yyyyMMdd') >= EffectiveDate AND FORMAT(GETDATE(),'yyyyMMdd')<ExpiredDate";
            }
            else
            {
                GeneralHelper.ReturnValidation(result, "User ID belum terdaftar dalam aplikasi ISea");
                return result;
            }

            result = DBHelper.ExecuteNonQuery_CommonCommand(parSqlCommand, strSQL, sqlParameters);
            if (!result.Success)
                return result;

            strSQL = @"SELECT PhoneNo FROM CorporateGroupISea.dbo.UserInternet WHERE UserID=@parUserID AND FORMAT(GETDATE(),'yyyyMMdd') >= EffectiveDate AND FORMAT(GETDATE(),'yyyyMMdd')<ExpiredDate";
            result = DBHelper.ReadAllRows_CommonCommand(parSqlCommand, ref sqlResults, strSQL, sqlParameters);
            if (!result.Success)
                return result;
            if (sqlResults.Count > 0)
            {
                userData.phoneNo = sqlResults[0]["PhoneNo"];
            }

            if (string.IsNullOrEmpty(userData.phoneNo))
            {
                GeneralHelper.ReturnValidation(result, "No HP atas User ID " + userData.userID + " tidak ditemukan");
                return result;
            }

            sqlParameters.Add(new DBHelper.Parameter("@MobileNo", userData.phoneNo, SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@SMS", "Password atas User ID " + userData.userID + " adalah " + NewPwdPlaint + " .Silakan login pada aplikasi ISea", SqlDbType.VarChar));

            strSQL = @"INSERT INTO CorporateGroupOther.dbo.SMSRequest (ApplicationPriority, ApplicationCode, ApplicationTime, SMSRecipient, SMSMessage, ModemCode, AlertID, SMSIncomingID) 
			                                VALUES ('2', 'ITP-MOBILE', FORMAT(GETDATE(), 'yyyyMMddHHmmss'), @MobileNo, @SMS, '02', 0, 0)";
            result = DBHelper.ExecuteNonQuery_CommonCommand(parSqlCommand, strSQL, sqlParameters);
            if (!result.Success) return result;

            return result;
        }
        public SimpleResult ValidateChangePassword(AuthenticationModel userData)
        {
            var maxCharPwd = SysConfig.ExpiredUserPwdMonth;
            if (userData.newPassword.Length < int.Parse(maxCharPwd))
            {
                GeneralHelper.ReturnValidation(result, "Panjang password minimal " + maxCharPwd + " karakter");
                return result;
            }
            if (userData.password.Trim() == userData.newPassword.Trim())
            {
                GeneralHelper.ReturnValidation(result, "Password baru dan password lama tidak boleh sama");
                return result;
            }
            if (userData.newPassword != userData.confirmPassword)
            {
                GeneralHelper.ReturnValidation(result, "Password baru dan konfirmasi password harus sama");
                return result;
            }
            string tmpValid = PasswordGenerator.IsValidPassword(userData.newPassword.Trim());
            if (!string.IsNullOrEmpty(tmpValid))
            {
                GeneralHelper.ReturnValidation(result, tmpValid);
                return result;
            }

            string tmpErrMessageBannedWords = "Password Anda lemah dan/atau umum digunakan. Ikuti kebijakan yang ada di halaman ini ";
            strSQL = "SELECT BannedWords FROM DBA.dbo.ProhibitWord WITH (NOLOCK) WHERE LOWER(BannedWords) = '" + userData.newPassword.Trim() + "' ";
            result = DBHelper.ReadAllRows(ref sqlResults, strSQL);
            if (!result.Success)
                return result;
            if (sqlResults.Count > 0)
            {
                GeneralHelper.ReturnValidation(result, tmpErrMessageBannedWords);
                return result;
            }

            //'check if password contain prohibited word 
            strSQL = "SELECT LOWER(BannedWords) AS BannedWords FROM DBA.dbo.ProhibitContainWord";
            result = DBHelper.ReadAllRows(ref sqlResults, strSQL);
            if (!result.Success)
                return result;
            foreach (var x in sqlResults)
            {
                if (userData.newPassword.Trim().ToLower().Contains(x["BannedWords"]))
                {
                    GeneralHelper.ReturnValidation(result, tmpErrMessageBannedWords);
                    return result;
                }
            }
            sqlParameters.Clear();
            sqlParameters.Add(new DBHelper.Parameter("@parUserID", userData.userID, SqlDbType.VarChar));

            strSQL = "SELECT TOP 1 Password FROM [CorporateGroupIsea].dbo.[UserInternet] WHERE UserID=@parUserID AND FORMAT(GETDATE(),'yyyyMMdd') >= EffectiveDate AND FORMAT(GETDATE(),'yyyyMMdd')<ExpiredDate";
            result = DBHelper.ReadAllRows(ref sqlResults, strSQL, sqlParameters);
            if (!result.Success)
                return result;
            foreach (var x in sqlResults)
            {
                var Password = x["Password"];
                var isValidPwd = PasswordGenerator.VerifyPassword(userData.password, Password);
                if (!isValidPwd)
                {
                    GeneralHelper.ReturnValidation(result, "Password lama tidak valid");
                    return result;
                }
            }
            return result;
        }
        public SimpleResult ValidateResetPassword(AuthenticationModel userData)
        {
            sqlParameters.Clear();
            sqlParameters.Add(new DBHelper.Parameter("@parEmail", userData.email, SqlDbType.VarChar));

            strSQL = @"SELECT * FROM CorporateGroupIsea.dbo.UserInternet where Email=@parEmail AND FORMAT(GETDATE(),'yyyyMMdd') >= EffectiveDate AND FORMAT(GETDATE(),'yyyyMMdd')<ExpiredDate";
            result = DBHelper.ReadAllRows(ref sqlResults_, strSQL, sqlParameters);
            if (!result.Success)
                return result;
            if (sqlResults_.Count == 0)
            {
                GeneralHelper.ReturnValidation(result, "User ID belum terdaftar dalam sistem ISea");
                return result;
            }
            else
            {
                if (string.IsNullOrEmpty(sqlResults_[0]["PhoneNo"]))
                {
                    GeneralHelper.ReturnValidation(result, "No Hp atas email " + userData.email + " tidak ditemukan didalam sistem. harap hubungi tim indocement.");
                    return result;
                }
                userData.userID = sqlResults_[0]["UserID"];
            }

            return result;
        }
        public SimpleResult ChangePassword(AuthenticationModel userData)
        {
            sqlParameters.Clear();
            sqlParameters.Add(new DBHelper.Parameter("@parUserID", userData.userID, SqlDbType.VarChar));
            string NewPwdEncript = PasswordGenerator.HashPassword(userData.newPassword);
            sqlParameters.Add(new DBHelper.Parameter("@newPassword", NewPwdEncript, SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@PasswordExpiredDate", DateTime.Now.AddMonths(int.Parse(SysConfig.ExpiredUserPwdMonth)).ToString("yyyyMMdd"), SqlDbType.VarChar));
            var query = new List<string>();
            strSQL = @"UPDATE [CorporateGroupIsea].dbo.[UserInternet] SET Password = @newPassword, PasswordExpiredDate = @PasswordExpiredDate WHERE UserID=@parUserID  AND FORMAT(GETDATE(),'yyyyMMdd') >= EffectiveDate AND FORMAT(GETDATE(),'yyyyMMdd')<ExpiredDate";
            query.Add(strSQL);
            result = DBHelper.ExecuteNonQuery(query, sqlParameters);
            return result;
        }
        public SimpleResult UpdateProfile(AuthenticationModel userData)
        {
            sqlParameters.Clear();
            sqlParameters.Add(new DBHelper.Parameter("@parUserID", userData.userID, SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@parName", userData.Name, SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@parEmail", userData.email, SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@parPhoneNo", userData.phoneNo, SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@parRoleID", userData.RoleID, SqlDbType.VarChar));
            sqlParameters.Add(new DBHelper.Parameter("@parProfilePhoto", userData.ProfilePhotoName, SqlDbType.VarChar));

            var querie = new List<string>();
            strSQL = @"UPDATE CorporateGroupISea.dbo.UserInternet 
                       SET [Name] = @parName, [Email] = @parEmail, [PhoneNo] = @parPhoneNo, [RoleID] = @parRoleID, [ProfilePhoto] = @parProfilePhoto
                       WHERE UserID=@parUserID AND FORMAT(GETDATE(),'yyyyMMdd') >= EffectiveDate AND FORMAT(GETDATE(),'yyyyMMdd')<ExpiredDate";
            querie.Add(strSQL);
            result = DBHelper.ExecuteNonQuery(querie, sqlParameters);


            if (!string.IsNullOrEmpty(userData.ProfilePhotoBase64))
            {
                string dirPath = "\\PROFILE\\";
                if (!Directory.Exists(dirPath))
                {
                    Directory.CreateDirectory(dirPath);
                }

                string fileName = userData.ProfilePhotoName;

                if (string.IsNullOrEmpty(fileName))
                {
                    fileName = $"IMG_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                }

                ImageHelper.SaveImage(userData.ProfilePhotoBase64, fileName, dirPath);
            }

            return result;
        }
    }
}
