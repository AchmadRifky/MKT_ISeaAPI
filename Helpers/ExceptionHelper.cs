using ISeaAPI.Models;
using Microsoft.Data.SqlClient;

namespace ISeaAPI.Helpers
{
    public static class ExceptionHelper
    {
        public static int insertErrorLog(this Exception exception, AuthenticationModel token, string controller, string json = "")
        {
            int errorId;

            Int32 newProdID = 0;
            string coyCode = "SYS";
            string createBy = "SYSTEM";
            try
            {
                if (token != null)
                {
                    createBy = token.userID.ToString();
                    coyCode = token.CompanyCode.ToString();
                }
            }
            catch (Exception ex) { }

            SqlTransaction objTran;
            SqlConnection con = new SqlConnection(SysConfig.ConString);
            con.Open();
            objTran = con.BeginTransaction();
            using (var command = new SqlCommand("", con, objTran))
            {

                command.Parameters.AddWithValue("@Exception", exception.Message.ToString());
                command.Parameters.AddWithValue("@StackTrace", exception.ToString());
                command.Parameters.AddWithValue("@Controller", controller);
                command.Parameters.AddWithValue("@CreatedBy", createBy);
                command.Parameters.AddWithValue("@json", json);
                command.Parameters.AddWithValue("@CompanyCode", coyCode);
                command.CommandText = @"INSERT INTO CorporateGroupMyTiro.dbo.ErrorLog
                            ( CompanyCode, ErrorMessage, StackTrace, Controller, CreatedBy, CreatedDate, Json)
                            VALUES( @CompanyCode, @Exception, @StackTrace, @Controller, @CreatedBy, GETDATE(), @json)
                            SELECT CAST(SCOPE_IDENTITY() AS INT) AS ERRORID";

                errorId = Convert.ToInt16(command.ExecuteScalar());
                objTran.Commit();
                con.Close();
            }

            return newProdID;
        }
    }
}
