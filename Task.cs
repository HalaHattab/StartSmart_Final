using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using System.Xml.Linq;

namespace StartSmart
{
    public class Task
    {
        private string name = "";
        private string course ="";
        private DateTime date;
        private string status = "";

        public Task()
        {
        }

        public string Name 
        {
            set { name = value; }
            get { return name; }
        }

        public string Course
        {
            set { course = value; }
            get { return course; }
        }

        public DateTime Date
        {
            set { date = value; }
            get { return date; }
        }

        public string Status
        {
            set { status = value; }
            get { return status; }
        }
    }
}
    

