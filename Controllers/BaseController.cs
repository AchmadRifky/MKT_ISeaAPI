using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using ISeaAPI.Models;
using ISeaAPI.Providers;
using ISeaAPI.Security;
using NLog;
using System.Net;
using System.Security.Claims;

namespace ISeaAPI.Controllers
{
    public class BaseController : Controller
    {
        protected const string unhandledErrorMessage = "There is an error occurred on the system. Please call MIS Helpdesk Indocement.";
        protected AuthenticationModel token { get; private set; }
        protected static Logger logger { get; set; }
        protected AuthenticationProvider authenticationProvider { get; set; }

        public static object requestLock = new object();
        public override void OnActionExecuting(ActionExecutingContext controllerContext)
        {
            //get token value
            if (token == null)
            {
                token = new AuthenticationModel();
                var request = controllerContext.HttpContext.Request;
                var authorization = request.Headers.Authorization;
                if (string.IsNullOrWhiteSpace(authorization) || !authorization.ToString().StartsWith("Bearer "))
                {

                }
                else
                {

                    try
                    {
                        string strError = "";
                        string inputtedToken = authorization.ToString().Substring("Bearer ".Length).Trim(); ;
                        var simplePrinciple = JWTManager.GetPrincipal(ref strError, inputtedToken);
                        if (simplePrinciple == null)
                        {
                            throw new Exception(strError);
                        }
                        var identity = simplePrinciple.Identity as ClaimsIdentity;

                        if (identity != null && identity.IsAuthenticated)
                        {
                            var email = identity.FindFirst(ClaimTypes.Email);
                            var deviceID = identity.FindFirst(ClaimTypes.Sid);
                            var companyCode = identity.FindFirst(ClaimTypes.PrimaryGroupSid);
                            var ktp = identity.FindFirst(ClaimTypes.SerialNumber);
                            var phoneNo = identity.FindFirst(ClaimTypes.MobilePhone);
                            var firstTimeLogin = identity.FindFirst(ClaimTypes.Authentication);
                            var status = identity.FindFirst(ClaimTypes.Hash);
                            var lastLoginTimestamp = identity.FindFirst(ClaimTypes.DateOfBirth);
                            var name = identity.FindFirst(ClaimTypes.Name);
                            var role = identity.FindFirst(ClaimTypes.Role);
                            if (!string.IsNullOrEmpty(inputtedToken))
                                this.token.token = inputtedToken;
                            if (email != null && email.Value != null)
                                this.token.email = email?.Value;
                            if (deviceID != null && deviceID.Value != null)
                                this.token.deviceId = deviceID?.Value;
                            if (companyCode != null && companyCode.Value != null)
                                this.token.CompanyCode = companyCode?.Value;
                            if (ktp != null && ktp.Value != null)
                                this.token.KTP = ktp?.Value;
                            if (phoneNo != null && phoneNo.Value != null)
                                this.token.phoneNo = phoneNo?.Value;
                            if (status != null && status.Value != null)
                                this.token.status = status?.Value;
                            if (lastLoginTimestamp != null && lastLoginTimestamp.Value != null)
                                this.token.LastLoginTimestamp = lastLoginTimestamp?.Value;
                            if (name != null && name.Value != null)
                                this.token.Name = name?.Value;
                            if (role != null && role.Value != null)
                                this.token.RoleID = role?.Value;

                            requestLock = new object();
                        }
                    }
                    catch (Exception ex)
                    {
                        //if JwtManager.GetPrincipal(token) error because expired, do nothing
                        controllerContext.Result = new UnauthorizedObjectResult(new
                        {
                            message = ex.Message
                        });
                        return;
                    }
                }
            }

            if (authenticationProvider == null) { authenticationProvider = new AuthenticationProvider(token); }
            if (logger == null) logger = LogManager.GetCurrentClassLogger();
        }

    }
}
