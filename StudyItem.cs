using System;

namespace StartSmart
{
    public class StudyItem
    {
        public string Title { get ; set; }
        public string Category { get ; set; }

        public StudyItem() { }

        public StudyItem(string title, string category)
        {
            Title = title;
            Category = category;
        }

        public virtual string GetDisplay()
        {
            return Title + " [" + Category + "]";
        }
    }
}