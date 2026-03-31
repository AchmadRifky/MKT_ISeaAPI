namespace ISeaAPI.Helpers
{
    public class ImageHelper
    {
        public static void SaveImage(string base64image, string imgName, string folderPath = "")
        {
            string dirPath = SysConfig.DataUpload + folderPath;
            byte[] imgByteArray = Convert.FromBase64String(base64image);
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);

            File.WriteAllBytes(dirPath + imgName, imgByteArray);
        }

        public static string ConvertImgToBase64(string imgName, string folderPath = "")
        {
            string dirPath = SysConfig.DataUpload + folderPath;
            if (!File.Exists(dirPath + imgName)) return "";
            byte[] imgByteArray = File.ReadAllBytes(dirPath + imgName);
            return Convert.ToBase64String(imgByteArray);
        }
    }
}
