namespace StartSmart
{
    partial class CoursesDetails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);

        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CoursesDetails));
            comb = new ComboBox();
            lbl = new Label();
            pictureBox1 = new PictureBox();
            lbl2 = new Label();
            lbl3 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // comb
            // 
            comb.FormattingEnabled = true;
            comb.Items.AddRange(new object[] { "C", "Java", "Calculus1", "Calculus2", "Physics1", "Problem Solving", "Introduction of IT" });
            comb.Location = new Point(226, 30);
            comb.Name = "comb";
            comb.Size = new Size(202, 28);
            comb.TabIndex = 0;
            comb.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // lbl
            // 
            lbl.BackColor = Color.WhiteSmoke;
            lbl.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl.ForeColor = Color.Black;
            lbl.Location = new Point(33, 117);
            lbl.Name = "lbl";
            lbl.Size = new Size(554, 419);
            lbl.TabIndex = 1;
            lbl.Text = resources.GetString("lbl.Text");
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.hihhh1;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(608, 117);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(373, 326);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // lbl2
            // 
            lbl2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lbl2.ForeColor = Color.Black;
            lbl2.Location = new Point(33, 30);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(155, 35);
            lbl2.TabIndex = 3;
            lbl2.Text = "Choose Course:";
            // 
            // lbl3
            // 
            lbl3.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl3.ForeColor = Color.DimGray;
            lbl3.Location = new Point(627, 56);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(314, 44);
            lbl3.TabIndex = 4;
            lbl3.Text = "C programming";
            lbl3.TextAlign = ContentAlignment.TopCenter;
            lbl3.Click += lbl3_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(736, 468);
            button1.Name = "button1";
            button1.Size = new Size(155, 45);
            button1.TabIndex = 5;
            button1.Text = "Study Tips";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1004, 552);
            Controls.Add(button1);
            Controls.Add(lbl3);
            Controls.Add(lbl2);
            Controls.Add(pictureBox1);
            Controls.Add(lbl);
            Controls.Add(comb);
            ForeColor = Color.WhiteSmoke;
            Name = "Form4";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CoursecDetails";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox comb;
        private Label lbl;
        private PictureBox pictureBox1;
        private Label lbl2;
        private Label lbl3;
        private Button button1;
    }
}