namespace StartSmart
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            btnNext = new Button();
            txtStatus = new ComboBox();
            txtCoures = new ComboBox();
            btnClear = new Button();
            btnAdd = new Button();
            pictureBox1 = new PictureBox();
            dateTimePicker1 = new DateTimePicker();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtTask = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnNext);
            panel1.Controls.Add(txtStatus);
            panel1.Controls.Add(txtCoures);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtTask);
            panel1.Location = new Point(0, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(426, 458);
            panel1.TabIndex = 1;
            // 
            // btnNext
            // 
            btnNext.Image = (Image)resources.GetObject("btnNext.Image");
            btnNext.Location = new Point(261, 362);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(60, 56);
            btnNext.TabIndex = 14;
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // txtStatus
            // 
            txtStatus.FormattingEnabled = true;
            txtStatus.Items.AddRange(new object[] { "Pending ", "Completed " });
            txtStatus.Location = new Point(216, 293);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(151, 28);
            txtStatus.TabIndex = 13;
            // 
            // txtCoures
            // 
            txtCoures.FormattingEnabled = true;
            txtCoures.Items.AddRange(new object[] { "Calculus 1", "Physics", "C", " Information Technology", "Java", "Problem Solving", "Calculus 2" });
            txtCoures.Location = new Point(216, 96);
            txtCoures.Name = "txtCoures";
            txtCoures.Size = new Size(151, 28);
            txtCoures.TabIndex = 12;
            txtCoures.SelectedIndexChanged += txtCoures_SelectedIndexChanged;
            // 
            // btnClear
            // 
            btnClear.Image = (Image)resources.GetObject("btnClear.Image");
            btnClear.Location = new Point(178, 362);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(60, 56);
            btnClear.TabIndex = 11;
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnAdd
            // 
            btnAdd.Image = (Image)resources.GetObject("btnAdd.Image");
            btnAdd.Location = new Point(94, 362);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(58, 56);
            btnAdd.TabIndex = 10;
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.enter_1_;
            pictureBox1.Location = new Point(87, 33);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(45, 35);
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(216, 228);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(151, 27);
            dateTimePicker1.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Emoji", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(69, 299);
            label5.Name = "label5";
            label5.Size = new Size(80, 22);
            label5.TabIndex = 7;
            label5.Text = "Status : ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Emoji", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(61, 233);
            label4.Name = "label4";
            label4.Size = new Size(101, 22);
            label4.TabIndex = 6;
            label4.Text = "Due Date :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Emoji", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(74, 161);
            label3.Name = "label3";
            label3.Size = new Size(58, 22);
            label3.TabIndex = 5;
            label3.Text = "Task :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Emoji", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(61, 97);
            label2.Name = "label2";
            label2.Size = new Size(88, 22);
            label2.TabIndex = 4;
            label2.Text = "Courses :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(138, 33);
            label1.Name = "label1";
            label1.Size = new Size(161, 27);
            label1.TabIndex = 3;
            label1.Text = "Add new Task : ";
            // 
            // txtTask
            // 
            txtTask.Location = new Point(216, 161);
            txtTask.Name = "txtTask";
            txtTask.Size = new Size(151, 27);
            txtTask.TabIndex = 1;
            txtTask.Text = " ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(426, 456);
            Controls.Add(panel1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private PictureBox pictureBox1;
        private DateTimePicker dateTimePicker1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtTask;
        private Button btnClear;
        private Button btnAdd;
        private ComboBox txtCoures;
        private ComboBox txtStatus;
        private Button btnNext;
    }
}
