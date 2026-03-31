namespace ISeaAPI.Models
{
    public class AuthenticationModel
    {
        public string userID { get; set; } = "";
        public string email { get; set; } = "";
        public string deviceId { get; set; } = "";
        public string KTP { set; get; } = "";
        public string token { get; set; } = "";
        public string numberOfResendOTP { get; set; } = "";
        public string status { get; set; } = "";
        public string forceChangedPassword { get; set; } = "";
        public string isVerifyDevice { get; set; } = "";
        public string phoneNo { get; set; } = "";
        public string CompanyCode { get; set; } = "";
        public string LastLoginTimestamp { get; set; } = "";
        public string tokenFCM { get; set; } = "";
        public string version { get; set; } = "";
        public string password { get; set; } = "";
        public string newPassword { get; set; } = "";
        public string confirmPassword { get; set; } = "";
        public string Name { get; set; } = "";
        public string RoleID { get; set; } = "";
        public string flgResendOTP { get; set; } = "";
        public string ProfilePhotoName{ get; set; } = "";
        public string ProfilePhotoBase64 { get; set; } = "";
        public string SessionExp { get; set; } = "";
    }
    public class MenuModel
    {
        public string name { get; set; } = "";
        public string path { get; set; } = "";
        public string icon { get; set; } = "";
    }
    public class UserModel
    {
        public string userID { get; set; } = "";
        public string name { get; set; } = "";
        public string whatsapp { get; set; } = "";
        public string address { get; set; } = "";
        public string email { get; set; } = "";
        public string customerType { get; set; } = "";
        public string customerTypeName { get; set; } = "";
        public List<CustomerModel> customerList { get; set; } = new List<CustomerModel>();
        public string[] selectedMenus { get; set; } = [];
        public string[] MenuName { get; set; } = [];
    }

    public class CustomerModel
    {
        public string customerCode { get; set; } = "";
        public string customerName { get; set; } = "";
        public string projectCode { get; set; } = "";
        public string projectName { get; set; } = "";
    }
}
