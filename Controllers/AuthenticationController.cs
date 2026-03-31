using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using ISeaAPI.Helpers;
using ISeaAPI.Models;
using System.Data;
using static ISeaAPI.Helpers.DBHelper;

namespace ISeaAPI.Controllers
{
    [Route("api/Authentication")]
    public class AuthenticationController : BaseController
    {
        [HttpPost("Login")]
        public IActionResult Login([FromBody] AuthenticationModel payload)
        {
            lock (requestLock)
            {
                try
                {
                    logger.Info("START Authentication/Login " + SerializationHelper.ObjectToJsonString(payload));

                    var result = authenticationProvider.login(ref payload);
                    if (!result.Success)
                    {
                        if (result.FlagValidation)
                            return BadRequest(result.CombinedMessages);

                        throw new Exception(result.CombinedMessages);
                    }

                    logger.Info("END Authentication/Login " + SerializationHelper.ObjectToJsonString(payload));
                    return Ok((String)SerializationHelper.ObjectToJsonString(payload));
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    ExceptionHelper.insertErrorLog(ex, token, "api/Authentication/Login", SerializationHelper.ObjectToJsonString(payload));
                    return StatusCode(500, unhandledErrorMessage);
                }

            }

        }

        [HttpGet("GetOneTimePassword")]
        public IActionResult GetOneTimePassword(string userId, string resend, string deviceID = "", string NumberOfResend = "0")
        {
            try
            {
                logger.Info("START Authentication/GetOneTimePassword " + string.Concat(userId, " ", resend, " ", deviceID, " ", NumberOfResend));
                if (SysConfig.FlagBypassOTP.Equals("1"))
                {
                    return Ok((String)SerializationHelper.ObjectToJsonString("SUCCESS"));
                }

                var result = authenticationProvider.GetOneTimePassword(userId, resend, deviceID, NumberOfResend);
                if (!result.Success)
                {
                    if (result.FlagValidation)
                        return BadRequest(result.CombinedMessages);

                    throw new Exception(result.CombinedMessages);
                }

                if (result.tmpMessage.Left(7).ToUpper() != "SUCCESS")
                {
                    return BadRequest(result.tmpMessage);
                }

                logger.Info("END Authentication/GetOneTimePassword " + string.Concat(userId, " ", resend, " ", deviceID, " ", NumberOfResend));
                return Ok((String)SerializationHelper.ObjectToJsonString(result.tmpMessage));
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                ExceptionHelper.insertErrorLog(ex, token, "api/Authentication/GetOneTimePassword", SerializationHelper.ObjectToJsonString(string.Concat(userId, " ", resend, " ", deviceID)));
                return StatusCode(500, unhandledErrorMessage);
            }

        }

        [HttpGet("ValidateOneTimePassword")]
        public IActionResult ValidateOneTimePassword(string userId, string otpCode, string deviceID = "", string isReset = "0")
        {
            try
            {
                logger.Info("START Authentication/ValidateOneTimePassword " + string.Concat(userId, " ", otpCode, " ", deviceID, " ", isReset));


                var result = authenticationProvider.ValidateOneTimePassword(userId, otpCode, deviceID);
                if (!result.Success)
                {
                    if (result.FlagValidation)
                        return BadRequest(result.CombinedMessages);

                    throw new Exception(result.CombinedMessages);
                }

                if (SysConfig.FlagBypassOTP.Equals("1"))
                {
                    result.tmpMessage = "";// sukses otp 
                }

                if (string.IsNullOrEmpty(result.tmpMessage) && isReset == "1")
                {
                    using (SqlConnection sqlConnection = new SqlConnection(SysConfig.ConString))
                    {
                        sqlConnection.Open();
                        using (SqlTransaction sqlTransaction = sqlConnection.BeginTransaction())
                        {
                            using (SqlCommand sqlCommand = new SqlCommand())
                            {
                                try
                                {
                                    sqlCommand.Connection = sqlConnection;
                                    sqlCommand.CommandType = CommandType.Text;
                                    sqlCommand.Transaction = sqlTransaction;
                                    sqlCommand.CommandTimeout = DBHelper.DEFAULT_TIMEOUT;
                                    var payload = new AuthenticationModel();
                                    payload.userID = userId;
                                    payload.deviceId = deviceID;
                                    var objResult = authenticationProvider.ResetPassword(ref payload, sqlCommand);
                                    if (!objResult.Success)
                                    {
                                        if (objResult.FlagValidation)
                                        {
                                            return BadRequest(objResult.CombinedMessages);
                                        }

                                        throw new Exception(objResult.CombinedMessages);
                                    }

                                    sqlTransaction.Commit();

                                }
                                catch (Exception ex)
                                {
                                    //Rollback transaction
                                    sqlTransaction.Rollback();
                                    throw ex;
                                }
                            }
                        }
                    }
                }


                logger.Info("END Authentication/ValidateOneTimePassword " + string.Concat(userId, " ", otpCode, " ", deviceID, " ", isReset));
                return Ok((String)SerializationHelper.ObjectToJsonString(result.tmpMessage));
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                ExceptionHelper.insertErrorLog(ex, token, "api/Authentication/ValidateOneTimePassword", SerializationHelper.ObjectToJsonString(string.Concat(userId, " ", otpCode, " ", deviceID, " ", isReset)));
                return StatusCode(500, unhandledErrorMessage);
            }

        }

        [Authorize]
        [HttpPost("ValidateChangePassword")]
        public IActionResult ValidateChangePassword([FromBody] AuthenticationModel payload)
        {
            lock (requestLock)
            {
                try
                {
                    logger.Info("START Authentication/ValidateChangePassword " + SerializationHelper.ObjectToJsonString(payload));

                    var result = authenticationProvider.ValidateChangePassword(payload);
                    if (!result.Success)
                    {
                        if (result.FlagValidation)
                            return BadRequest(result.CombinedMessages);

                        throw new Exception(result.CombinedMessages);
                    }

                    logger.Info("END Authentication/ValidateChangePassword " + SerializationHelper.ObjectToJsonString(payload));
                    return Ok((String)SerializationHelper.ObjectToJsonString(payload));
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    ExceptionHelper.insertErrorLog(ex, token, "api/Authentication/ValidateChangePassword", SerializationHelper.ObjectToJsonString(payload));
                    return StatusCode(500, unhandledErrorMessage);
                }

            }

        }

        [HttpPost("ValidateResetPassword")]
        public IActionResult ValidateResetPassword([FromBody] AuthenticationModel payload)
        {
            lock (requestLock)
            {
                try
                {
                    logger.Info("START Authentication/ValidateResetPassword " + SerializationHelper.ObjectToJsonString(payload));

                    var result = authenticationProvider.ValidateResetPassword(payload);
                    if (!result.Success)
                    {
                        if (result.FlagValidation)
                            return BadRequest(result.CombinedMessages);

                        throw new Exception(result.CombinedMessages);
                    }

                    logger.Info("END Authentication/ValidateResetPassword " + SerializationHelper.ObjectToJsonString(payload));
                    return Ok((String)SerializationHelper.ObjectToJsonString(payload));
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    ExceptionHelper.insertErrorLog(ex, token, "api/Authentication/ValidateResetPassword", SerializationHelper.ObjectToJsonString(payload));
                    return StatusCode(500, unhandledErrorMessage);
                }

            }

        }

        [Authorize]
        [HttpPost("ChangePassword")]
        public IActionResult ChangePassword([FromBody] AuthenticationModel payload)
        {
            lock (requestLock)
            {
                try
                {
                    logger.Info("START Authentication/ChangePassword " + SerializationHelper.ObjectToJsonString(payload));

                    var result = authenticationProvider.ChangePassword(payload);
                    if (!result.Success)
                    {
                        if (result.FlagValidation)
                            return BadRequest(result.CombinedMessages);

                        throw new Exception(result.CombinedMessages);
                    }

                    logger.Info("END Authentication/ChangePassword " + SerializationHelper.ObjectToJsonString(payload));
                    return Ok((String)SerializationHelper.ObjectToJsonString(payload));
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    ExceptionHelper.insertErrorLog(ex, token, "api/Authentication/ChangePassword", SerializationHelper.ObjectToJsonString(payload));
                    return StatusCode(500, unhandledErrorMessage);
                }

            }

        }

        [Authorize]
        [HttpPost("UpdateProfile")]
        public IActionResult UpdateProfile([FromBody] AuthenticationModel payload)
        {
            lock (requestLock)
            {
                try
                {
                    logger.Info("START Authentication/UpdateProfile " + SerializationHelper.ObjectToJsonString(payload));

                    var result = authenticationProvider.UpdateProfile(payload);
                    if (!result.Success)
                    {
                        if (result.FlagValidation)
                            return BadRequest(result.CombinedMessages);

                        throw new Exception(result.CombinedMessages);
                    }

                    logger.Info("END Authentication/UpdateProfile " + SerializationHelper.ObjectToJsonString(payload));
                    return Ok((String)SerializationHelper.ObjectToJsonString(payload));
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    ExceptionHelper.insertErrorLog(ex, token, "api/Authentication/UpdateProfile", SerializationHelper.ObjectToJsonString(payload));
                    return StatusCode(500, unhandledErrorMessage);
                }

            }

        }

    }
}
