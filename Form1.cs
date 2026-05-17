using static System.Windows.Forms.DataFormats;
using System.IO;
namespace StartSmart
{
    public partial class Form1 : Form
    {
        public static Task[] tasks = new Task[100];
        public static int count = 0;

        public Form1()
        {
            InitializeComponent();

            this.BackColor = Color.FromArgb(15, 45, 61);
            txtTask.BackColor = Color.FromArgb(225, 245, 238);
            btnAdd.BackColor = Color.White;
            btnAdd.BackColor = Color.FromArgb(29, 158, 117);
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnClear.BackColor = Color.FromArgb(216, 90, 48);
            btnClear.ForeColor = Color.White;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnNext.BackColor = Color.FromArgb(29, 158, 117);
            btnNext.ForeColor = Color.White;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.FlatAppearance.BorderSize = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCoures.Text) ||
                string.IsNullOrWhiteSpace(txtTask.Text) ||
                string.IsNullOrWhiteSpace(txtStatus.Text))
            {

                MessageBox.Show(this, "Please fill all fields!", "Error");
                return;
            }

            Task t = new Task(); 
           

            t.Course = txtCoures.Text;
            t.Name = txtTask.Text;
            t.Date = dateTimePicker1.Value;
            t.Status = txtStatus.Text;


            tasks[count] = t;
            count++;
            SaveToFile(t);


            txtTask.Text = "";
            txtCoures.SelectedIndex = -1;
            txtStatus.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            ViewTask f2 = new ViewTask();
            f2.ShowDialog();

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTask.Text = "";
            txtCoures.SelectedIndex = -1;
            txtStatus.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;

        }

        public void SaveToFile(Task t)
        {
            try
            {
                StreamWriter sw = new StreamWriter("tasks.txt", true); // true = append mode (adds data without deleting existing content)

                sw.WriteLine(t.Course + "," + t.Name + "," + t.Date + "," + t.Status);
                sw.Close();
            }
            catch (Exception e)
            {
                throw new ApplicationException(" An error occurred while saving the task : " + e);
            }

        }

        private void txtCoures_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
