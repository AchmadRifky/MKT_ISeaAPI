using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace ISeaAPI
{
    public class SysConfig
    {
        public static IConfiguration Configuration { get; set; }
        public static string ConString { get => Configuration["ConString"]; }
        public static string JWTSecretKey { get => Configuration["JWTSecretKey"]; }
        public static string JWTLifetimeMobile { get => Configuration["JWTLifetimeMobile"]; }
        public static string LengthTimeoutDB_Seconds { get => Configuration["LengthTimeoutDB_Seconds"]; }
        public static string JWTKeyId { get => Configuration["JWTKeyId"]; }
        public static string TokenLifetimeHours { get => Configuration["TokenLifetimeHours"]; }
        public static string RandomPassword { get => Configuration["RandomPassword"]; }
        public static string SMTPServer { get => Configuration["SMTPServer"]; }
        public static string SMTPPort { get => Configuration["SMTPPort"]; }
        public static string MaxCharPwd { get => Configuration["maxCharPwd"]; }
        public static string DataUpload { get => Configuration["DataUpload"]; }
        public static string FlagBypassOTP { get => Configuration["FlagBypassOTP"]; }
        public static string KeyAuthorize { get => Configuration["KeyAuthorize"]; }
        public static string isProd { get => Configuration["isProd"]; }
        public static string FileDirectoryInvoice { get => Configuration["FileDirectoryInvoice"]; }
        public static string ExpiredUserPwdMonth { get => Configuration["ExpiredUserPwdMonth"]; }
        public static string ISeaPath { get => Configuration["ISeaPath"]; }
    }
}
