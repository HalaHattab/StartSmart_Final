namespace StartSmart
{
    partial class ViewTask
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewTask));
            txtSearch = new TextBox();
            dataGridView1 = new DataGridView();
            colmCourse = new DataGridViewTextBoxColumn();
            colmTask = new DataGridViewTextBoxColumn();
            colmDate = new DataGridViewTextBoxColumn();
            colmStatus = new DataGridViewTextBoxColumn();
            btnDelete = new Button();
            btnUpdate = new Button();
            groupBox1 = new GroupBox();
            raBtnPen = new RadioButton();
            raBtnDon = new RadioButton();
            raBtnAll = new RadioButton();
            btnDone = new Button();
            monthCalendar1 = new MonthCalendar();
            label1 = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Top;
            txtSearch.Location = new Point(0, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search .. ";
            txtSearch.Size = new Size(984, 27);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.Enter += txtSearch_Enter;
            txtSearch.Leave += txtSearch_Leave;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.Menu;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Menu;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colmCourse, colmTask, colmDate, colmStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.InactiveCaption;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = SystemColors.ActiveCaptionText;
            dataGridView1.Location = new Point(12, 36);
            dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Menu;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.RowHeadersWidth = 51;
            dataGridViewCellStyle4.BackColor = SystemColors.Menu;
            dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView1.Size = new Size(590, 357);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            // 
            // colmCourse
            // 
            colmCourse.HeaderText = "Courses";
            colmCourse.MinimumWidth = 6;
            colmCourse.Name = "colmCourse";
            colmCourse.Width = 125;
            // 
            // colmTask
            // 
            colmTask.HeaderText = "Tasks";
            colmTask.MinimumWidth = 6;
            colmTask.Name = "colmTask";
            colmTask.Width = 125;
            // 
            // colmDate
            // 
            colmDate.HeaderText = "Due Date";
            colmDate.MinimumWidth = 6;
            colmDate.Name = "colmDate";
            colmDate.Width = 125;
            // 
            // colmStatus
            // 
            colmStatus.HeaderText = "Status";
            colmStatus.MinimumWidth = 6;
            colmStatus.Name = "colmStatus";
            colmStatus.Width = 125;
            // 
            // btnDelete
            // 
            btnDelete.Image = (Image)resources.GetObject("btnDelete.Image");
            btnDelete.Location = new Point(683, 387);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(48, 41);
            btnDelete.TabIndex = 2;
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Image = Properties.Resources.refresh;
            btnUpdate.Location = new Point(747, 386);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(48, 42);
            btnUpdate.TabIndex = 3;
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(raBtnPen);
            groupBox1.Controls.Add(raBtnDon);
            groupBox1.Controls.Add(raBtnAll);
            groupBox1.Font = new Font("Segoe UI Emoji", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.Brown;
            groupBox1.Location = new Point(61, 413);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(413, 73);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Task Status";
            // 
            // raBtnPen
            // 
            raBtnPen.AutoSize = true;
            raBtnPen.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            raBtnPen.ForeColor = Color.Black;
            raBtnPen.Location = new Point(256, 34);
            raBtnPen.Name = "raBtnPen";
            raBtnPen.Size = new Size(84, 24);
            raBtnPen.TabIndex = 2;
            raBtnPen.TabStop = true;
            raBtnPen.Text = "Pending";
            raBtnPen.UseVisualStyleBackColor = true;
            raBtnPen.CheckedChanged += raBtnPen_CheckedChanged;
            // 
            // raBtnDon
            // 
            raBtnDon.AutoSize = true;
            raBtnDon.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            raBtnDon.ForeColor = Color.Black;
            raBtnDon.Location = new Point(111, 34);
            raBtnDon.Name = "raBtnDon";
            raBtnDon.Size = new Size(104, 24);
            raBtnDon.TabIndex = 1;
            raBtnDon.TabStop = true;
            raBtnDon.Text = "Completed";
            raBtnDon.UseVisualStyleBackColor = true;
            raBtnDon.CheckedChanged += raBtnDon_CheckedChanged;
            // 
            // raBtnAll
            // 
            raBtnAll.AutoSize = true;
            raBtnAll.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            raBtnAll.ForeColor = Color.Black;
            raBtnAll.Location = new Point(16, 34);
            raBtnAll.Name = "raBtnAll";
            raBtnAll.Size = new Size(48, 24);
            raBtnAll.TabIndex = 0;
            raBtnAll.TabStop = true;
            raBtnAll.Text = "All";
            raBtnAll.UseVisualStyleBackColor = true;
            raBtnAll.CheckedChanged += raBtnAll_CheckedChanged;
            // 
            // btnDone
            // 
            btnDone.Image = Properties.Resources.check;
            btnDone.Location = new Point(810, 386);
            btnDone.Name = "btnDone";
            btnDone.Size = new Size(45, 41);
            btnDone.TabIndex = 6;
            btnDone.UseVisualStyleBackColor = true;
            btnDone.Click += btnDone_Click;
            // 
            // monthCalendar1
            // 
            monthCalendar1.Location = new Point(28, 59);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 7;
            monthCalendar1.TrailingForeColor = SystemColors.GradientActiveCaption;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Emoji", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Brown;
            label1.Location = new Point(79, 16);
            label1.Name = "label1";
            label1.Size = new Size(152, 24);
            label1.TabIndex = 8;
            label1.Text = "Tasks Calendar :";
            // 
            // panel1
            // 
            panel1.Controls.Add(monthCalendar1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(625, 74);
            panel1.Name = "panel1";
            panel1.Size = new Size(317, 285);
            panel1.TabIndex = 9;
            // 
            // ViewTask
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(984, 512);
            Controls.Add(panel1);
            Controls.Add(btnDone);
            Controls.Add(groupBox1);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(dataGridView1);
            Controls.Add(txtSearch);
            Name = "ViewTask";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ViewTask ";
            Load += ViewTask_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearch;
        private DataGridView dataGridView1;
        private Button btnDelete;
        private Button btnUpdate;
        private GroupBox groupBox1;
        private RadioButton raBtnPen;
        private RadioButton raBtnDon;
        private RadioButton raBtnAll;
        private DataGridViewTextBoxColumn colmCourse;
        private DataGridViewTextBoxColumn colmTask;
        private DataGridViewTextBoxColumn colmDate;
        private DataGridViewTextBoxColumn colmStatus;
        private Button btnDone;
        private MonthCalendar monthCalendar1;
        private Label label1;
        private Panel panel1;
    }
}