using static System.Windows.Forms.DataFormats;

namespace StartSmart
{
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
             
            this.BackColor = Color.FromArgb(15, 45, 61);
            txt1.BackColor = Color.FromArgb(225, 245, 238);
            txt2.BackColor = Color.FromArgb(225, 245, 238);
            button2.BackColor = Color.FromArgb(29, 158, 117);
            button2.ForeColor = Color.White;
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
            panel1.BackColor = Color.FromArgb(15, 45, 61);
        }

       

        private void button2_Click(object sender, EventArgs e)
        {
            string user = txt1.Text;
            string pass = txt2.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("InvalidLogin");
            }
            else if (pass.Length < 8 && !string.IsNullOrEmpty(user))
            {
                MessageBox.Show("Your password must have atLeast 8 characters!");
                return;
            }
            else
            {
                Student.CurrentUsername = user;
                this.Hide();
                MainForm main = new MainForm();
                main.StartPosition = FormStartPosition.CenterScreen;
                main.Show();
            }
           

            
        }
    }
}
