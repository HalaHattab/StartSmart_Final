using System;

namespace StartSmart
{
    public class Resource : StudyItem
    {
        public string URL { get; set; }

        public Resource() { }

        public Resource(string title, string category, string url)
            : base(title, category)
        {
            URL = url;
        }

        public override string GetDisplay()
        {
            return "🔗 " + Title + " → " + URL;
        }
    }
}