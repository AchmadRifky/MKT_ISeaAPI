using ISeaAPI.Helpers;

namespace ISeaAPI.Models
{
    public class SimpleResult
    {

        public bool Success { get; set; } = false;
        public bool FlagValidation { get; set; } = false;
        public string tmpMessage { get; set; } = "";

        public List<string> Messages { get; set; }

        public string CombinedMessages
        {
            get
            {
                var messages = string.Empty;
                for (int i = 0; i < Messages.Count; i++)
                {
                    messages += Messages[i].Trim();
                    if (i != Messages.Count - 1) messages += "\n";
                }
                return messages;
            }
        }

        public dynamic others { get; set; }

        public SimpleResult()
        {
            Messages = new List<string>();
            others = new DynamicJson();
        }


    }
}
