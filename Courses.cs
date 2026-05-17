using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace StartSmart
{
    public partial class Courses : Form
    {
        public Courses()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(247, 249, 248);
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            CoursesDetails f = new CoursesDetails();
            f.Show();
        }
    }
}
