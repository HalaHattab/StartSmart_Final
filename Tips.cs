using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace StartSmart
{
    public partial class Tips : Form
    {
        // قائمة لتخزين النصائح
        List<Tip> tipsList = new List<Tip>();

        public Tips()
        {
            InitializeComponent();
            LoadTips();
            LoadResources();
        }

        // زر إضافة نصيحة جديدة
        private void btnAddTip_Click(object sender, EventArgs e)
        {
            if (txtTip.Text == "")
            {
                MessageBox.Show("Please write a tip before adding!");
                return;
            }

            Tip t = new Tip();
            t.Title = txtTip.Text;
            t.Category = cmbCategory.Text;

            tipsList.Add(t);
            if (t.Category == "Study")
                listBoxTips.Items.Add("📚 " + t.Title + " ___ " + t.Category);
            else if (t.Category == "Programming")
                listBoxTips.Items.Add("💻 " + t.Title + " ___ " + t.Category);
            else
                listBoxTips.Items.Add("⏰ " + t.Title + " ___ " + t.Category);

            SaveTips();
            txtTip.Clear();
        }

        // زر حذف نصيحة
        private void btnDeleteTip_Click(object sender, EventArgs e)
        {
            if (listBoxTips.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a tip before deleting!");
                return;
            }

            tipsList.RemoveAt(listBoxTips.SelectedIndex);
            listBoxTips.Items.RemoveAt(listBoxTips.SelectedIndex);
            SaveTips();
        }

        // زر تعديل نصيحة
        private void btnEditTip_Click(object sender, EventArgs e)
        {
            if (listBoxTips.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a tip to edit!");
                return;
            }

            Tip t = tipsList[listBoxTips.SelectedIndex];
            txtTip.Text = t.Title;
            cmbCategory.Text = t.Category;

            tipsList.RemoveAt(listBoxTips.SelectedIndex);
            listBoxTips.Items.RemoveAt(listBoxTips.SelectedIndex);
            SaveTips();
        }

        // حفظ النصائح في ملف باستخدام StreamWriter
        private void SaveTips()
        {
            try
            {
                StreamWriter sw = new StreamWriter("tips.txt");
                foreach (Tip t in tipsList)
                    sw.WriteLine(t.Title + "|" + t.Category);
                sw.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving tips: " + ex.Message);
            }
        }

        // تحميل النصائح من ملف باستخدام StreamReader
        private void LoadTips()
        {
            if (!File.Exists("tips.txt")) return;
            try
            {
                StreamReader sr = new StreamReader("tips.txt");
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] parts = line.Split('|');
                    Tip t = new Tip();
                    t.Title = parts[0];
                    t.Category = parts[1];
                    tipsList.Add(t);
                    if (t.Category == "Study")
                        listBoxTips.Items.Add("📚 " + t.Title + " ___ " + t.Category);
                    else if (t.Category == "Programming")
                        listBoxTips.Items.Add("💻 " + t.Title + " ___ " + t.Category);
                    else
                        listBoxTips.Items.Add("⏰ " + t.Title + " ___ " + t.Category);
                }
                sr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading tips: " + ex.Message);
            }
        }

        // قائمة لتخزين المصادر
        List<Resource> resList = new List<Resource>();

        // زر إضافة مصدر جديد
        private void btnAddRes_Click(object sender, EventArgs e)
        {
            if (txtResURL.Text == "" || txtResName.Text == "")
            {
                MessageBox.Show("Fill all fields!");
                return;
            }

            Resource r = new Resource();
            r.Title = txtResName.Text;
            r.URL = txtResURL.Text;

            resList.Add(r);
            listBoxResources.Items.Add(r.Title + " ___ " + r.URL);

            SaveResources();
            txtResURL.Clear();
            txtResName.Clear();
        }

        // زر حذف مصدر
        private void btnDeleteRes_Click(object sender, EventArgs e)
        {
            if (listBoxResources.SelectedIndex == -1)
            {
                MessageBox.Show("Select a resource first!");
                return;
            }

            resList.RemoveAt(listBoxResources.SelectedIndex);
            listBoxResources.Items.RemoveAt(listBoxResources.SelectedIndex);
            SaveResources();
        }

        // زر تعديل مصدر
        private void btnEditRes_Click(object sender, EventArgs e)
        {
            if (listBoxResources.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a resource to edit!");
                return;
            }

            Resource r = resList[listBoxResources.SelectedIndex];
            txtResName.Text = r.Title;
            txtResURL.Text = r.URL;

            resList.RemoveAt(listBoxResources.SelectedIndex);
            listBoxResources.Items.RemoveAt(listBoxResources.SelectedIndex);
            SaveResources();
        }

        // حفظ المصادر في ملف باستخدام StreamWriter
        private void SaveResources()
        {
            try
            {
                StreamWriter sw = new StreamWriter("resources.txt");
                foreach (Resource r in resList)
                    sw.WriteLine(r.Title + "|" + r.URL);
                sw.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving resources: " + ex.Message);
            }
        }

        // تحميل المصادر من ملف باستخدام StreamReader
        private void LoadResources()
        {
            if (!File.Exists("resources.txt")) return;
            try
            {
                StreamReader sr = new StreamReader("resources.txt");
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] parts = line.Split('|');
                    Resource r = new Resource();
                    r.Title = parts[0];
                    r.URL = parts[1];
                    resList.Add(r);
                    listBoxResources.Items.Add(r.Title + " ___ " + r.URL);
                }
                sr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading resources: " + ex.Message);
            }
        }
        private void pnlAddResource_Paint(object sender, PaintEventArgs e)
        {
           
        }
    }
}