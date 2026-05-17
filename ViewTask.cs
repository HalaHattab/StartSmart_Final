using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace StartSmart
{
    public partial class ViewTask : Form
    {
        public ViewTask()
        {
            InitializeComponent();

            this.BackColor = Color.FromArgb(247, 249, 248);
            btnDelete.BackColor = Color.FromArgb(216, 90, 48);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnUpdate.BackColor = Color.FromArgb(29, 158, 117);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnDone.BackColor = Color.FromArgb(29, 158, 117);
            btnDone.ForeColor = Color.White;
            btnDone.FlatStyle = FlatStyle.Flat;
            btnDone.FlatAppearance.BorderSize = 0;
        }


        private void ViewTask_Load(object sender, EventArgs e)
        {
            ReadFromFile();
            BoldsDates();
        }
        public void ReadFromFile()
        {
            try
            {
                if (File.Exists("tasks.txt"))
                {
                    dataGridView1.Rows.Clear();
                    string[] lines = File.ReadAllLines("tasks.txt");

                    for (int i = 0; i < lines.Length; i++)
                    {
                        string[] data = lines[i].Split(',');
                        if (data.Length == 4)    // Not strictly necessary, but added due to an issue during testing before implementing input validation in the add button
                            dataGridView1.Rows.Add(data[0], data[1], data[2], data[3]);

                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error loading tasks: " + e.Message);
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count > 0)
            {

                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index); // SelectedRows[0] : First selected row

                SaveAllToFile();
            }
            else
            {
                MessageBox.Show("Please select a task to delete!");
            }
        }

        public void SaveAllToFile()
        {
            try
            {
                StreamWriter sw = new StreamWriter("tasks.txt");

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (!dataGridView1.Rows[i].IsNewRow)  // IsNewRow ; Skip the empty row that DataGridView adds for new input
                    {
                        sw.WriteLine(
                            dataGridView1.Rows[i].Cells[0].Value + "," +
                            dataGridView1.Rows[i].Cells[1].Value + "," +
                            dataGridView1.Rows[i].Cells[2].Value + "," +
                            dataGridView1.Rows[i].Cells[3].Value
                        );
                    }
                }

                sw.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error saving data: " + e.Message);
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count > 0)
            {
                int rowIndex = dataGridView1.SelectedRows[0].Index;


                dataGridView1.Rows[rowIndex].Cells[0].Value = dataGridView1.Rows[rowIndex].Cells[0].Value;
                dataGridView1.Rows[rowIndex].Cells[1].Value = dataGridView1.Rows[rowIndex].Cells[1].Value;
                dataGridView1.Rows[rowIndex].Cells[2].Value = dataGridView1.Rows[rowIndex].Cells[2].Value;
                dataGridView1.Rows[rowIndex].Cells[3].Value = dataGridView1.Rows[rowIndex].Cells[3].Value;

                SaveAllToFile();
                MessageBox.Show(this, "Task updated successfully!", "successed");
            }
            else
            {
                MessageBox.Show(this, "Please select a row first!", "Error");
            }
        }


        private void btnDone_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int rowIndex = dataGridView1.SelectedRows[0].Index;

                dataGridView1.Rows[rowIndex].Cells[3].Value = "Completed";

                SaveAllToFile();

                MessageBox.Show("Task marked as Completed !");
            }
            else
            {
                MessageBox.Show("Please select a task first!");
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return; //  Skip header row in DataGridView

            object value = dataGridView1.Rows[e.RowIndex].Cells[3].Value;

            if (value != null)
            {
                string status = value.ToString().Trim();

                if (status.ToLower() == "completed")
                {
                    dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                }
                else if (status.ToLower() == "pending")
                {
                    dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Gold;
                }
            }
        }

        private void BoldsDates()
        {

            int count = 0;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (!dataGridView1.Rows[i].IsNewRow)
                {
                    count++;
                }
            }

            DateTime[] dates = new DateTime[count];

            int index = 0;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (!dataGridView1.Rows[i].IsNewRow)
                {
                    dates[index] = Convert.ToDateTime(dataGridView1.Rows[i].Cells[2].Value);
                    index++;
                }
            }

            monthCalendar1.BoldedDates = dates;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.ToLower();
            if (search == "search...")
                search = "";

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (dataGridView1.Rows[i].IsNewRow)
                    continue;

                string task = dataGridView1.Rows[i].Cells[1].Value.ToString().ToLower();

                if (!string.IsNullOrWhiteSpace(task) && task.Contains(search))
                    dataGridView1.Rows[i].Visible = true;
                else
                    dataGridView1.Rows[i].Visible = false;
            }
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Search...")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }


        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Search...";
                txtSearch.ForeColor = Color.Gray;
            }
        }

        private void raBtnAll_CheckedChanged(object sender, EventArgs e)
        {
            if (raBtnAll.Checked)
            {
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (!dataGridView1.Rows[i].IsNewRow)
                        dataGridView1.Rows[i].Visible = true;
                }
            }
        }

        private void raBtnDon_CheckedChanged(object sender, EventArgs e)
        {

            if (raBtnDon.Checked)
            {
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (dataGridView1.Rows[i].IsNewRow)
                        continue;
                    string status = dataGridView1.Rows[i].Cells[3].Value.ToString();

                    if (status == "Completed")
                        dataGridView1.Rows[i].Visible = true;
                    else
                        dataGridView1.Rows[i].Visible = false;
                }
            }
        }

        private void raBtnPen_CheckedChanged(object sender, EventArgs e)
        {
            if (raBtnPen.Checked)
            {
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (dataGridView1.Rows[i].IsNewRow)
                        continue;
                    string status = dataGridView1.Rows[i].Cells[3].Value.ToString().Trim();

                    if (status == "Pending")
                        dataGridView1.Rows[i].Visible = true;
                    else
                        dataGridView1.Rows[i].Visible = false;
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}

