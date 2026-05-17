using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StartSmart
{
    public partial class MainForm : Form
    {

        public MainForm()
        {
            InitializeComponent();
           
        }


        private void btnCourses_MouseEnter(object sender, EventArgs e)
        {
            btnCourses.BackColor = Color.MidnightBlue;
        }

        private void btnCourses_MouseLeave(object sender, EventArgs e)
        {
            btnCourses.BackColor = Color.FromArgb(64, 64, 64);
        }
        private void btnTasks_MouseEnter(object sender, EventArgs e)
        {
            btnTasks.BackColor = Color.MidnightBlue;
        }

        private void btnTasks_MouseLeave(object sender, EventArgs e)
        {
            btnTasks.BackColor = Color.FromArgb(64, 64, 64);
        }

        private void btnTips_MouseEnter(object sender, EventArgs e)
        {
            btnTips.BackColor = Color.MidnightBlue;
        }

        private void btnTips_MouseLeave(object sender, EventArgs e)
        {
            btnTips.BackColor = Color.FromArgb(64, 64, 64);
        }


        private void btnTips_Click(object sender, EventArgs e)
        {
            Tips f = new Tips();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
        }
       

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                e.Cancel = true; // لا تغلق البرنامج إذا ضغط No
            }

        }


        private void exitToolStripMenuItem_Click(object sender, EventArgs e)//
        {
            Application.Exit();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)//
        {
            MessageBox.Show("Start Smart v1.0\nHelping CS students!", "About");
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblWelcomeUser.Text = "Welcome, " + Student.CurrentUsername;
            label2.Text = Student.CurrentUsername;
        }

        private void btnTasks_Click(object sender, EventArgs e)
        {
            Form1 task = new Form1();
            task.Show();
        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            Courses course = new Courses();
            course.Show();
        }
    }


}

