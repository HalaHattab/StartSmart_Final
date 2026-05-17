using System;

namespace StartSmart
{
    public class Tip : StudyItem
    {
        public Tip() { }

        public int Priority { get ; set ; }

      

        public Tip(string title, string category, int priority)
            : base(title, category)
        {
            Priority = priority;
        }

        public override string GetDisplay()
        {
            return "💡 " + Title + " [" + Category + "] - Priority: " + Priority;
        }
    }
}