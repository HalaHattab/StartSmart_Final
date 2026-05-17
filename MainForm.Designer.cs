namespace StartSmart
{
    partial class MainForm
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
            headerPanel = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel2 = new Panel();
            circle = new Label();
            label1 = new Label();
            panel3 = new Panel();
            label2 = new Label();
            lblUserName = new Label();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            tableLayoutPanel2 = new TableLayoutPanel();
            pnlCourses = new Panel();
            lblCourses = new Label();
            btnCourses = new Button();
            pnlTasks = new Panel();
            lblTasks = new Label();
            btnTasks = new Button();
            pnlTips = new Panel();
            lblTips = new Label();
            btnTips = new Button();
            lblWelcomeUser = new Label();
            lblQuestion = new Label();
            pnlTip = new Panel();
            lblTip = new Label();
            contentPanel = new Panel();
            headerPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            menuStrip1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            pnlCourses.SuspendLayout();
            pnlTasks.SuspendLayout();
            pnlTips.SuspendLayout();
            pnlTip.SuspendLayout();
            contentPanel.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.Controls.Add(tableLayoutPanel1);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 30);
            headerPanel.Margin = new Padding(4, 5, 4, 5);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1552, 142);
            headerPanel.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Black;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Controls.Add(panel3, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(4, 5, 4, 5);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1552, 142);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Desktop;
            panel2.Controls.Add(circle);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(4, 5);
            panel2.Margin = new Padding(4, 5, 4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(1078, 132);
            panel2.TabIndex = 0;
            // 
            // circle
            // 
            circle.BackColor = Color.Black;
            circle.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            circle.ForeColor = Color.RosyBrown;
            circle.Location = new Point(49, 63);
            circle.Margin = new Padding(4, 0, 4, 0);
            circle.Name = "circle";
            circle.Size = new Size(60, 58);
            circle.TabIndex = 1;
            circle.Text = "🔴 ";
            // 
            // label1
            // 
            label1.Font = new Font("Goudy Old Style", 36F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.LightGray;
            label1.Location = new Point(99, 32);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(337, 100);
            label1.TabIndex = 0;
            label1.Text = "Start Smart";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.Desktop;
            panel3.Controls.Add(label2);
            panel3.Controls.Add(lblUserName);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(1090, 5);
            panel3.Margin = new Padding(4, 5, 4, 5);
            panel3.Name = "panel3";
            panel3.Size = new Size(458, 132);
            panel3.TabIndex = 1;
            // 
            // label2
            // 
            label2.Font = new Font("Goudy Old Style", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.LightGray;
            label2.Location = new Point(19, 38);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(132, 103);
            label2.TabIndex = 6;
            label2.Text = "UserName";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUserName
            // 
            lblUserName.BackColor = SystemColors.Control;
            lblUserName.Font = new Font("Goudy Old Style", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserName.ForeColor = Color.White;
            lblUserName.Location = new Point(-573, 165);
            lblUserName.Margin = new Padding(4, 0, 4, 0);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(191, 54);
            lblUserName.TabIndex = 0;
            lblUserName.Text = "shatha";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(8, 3, 0, 3);
            menuStrip1.Size = new Size(1552, 30);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(116, 26);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(55, 24);
            helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(133, 26);
            aboutToolStripMenuItem.Text = "About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48.69281F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 51.30719F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 373F));
            tableLayoutPanel2.Controls.Add(pnlCourses, 0, 0);
            tableLayoutPanel2.Controls.Add(pnlTasks, 1, 0);
            tableLayoutPanel2.Controls.Add(pnlTips, 2, 0);
            tableLayoutPanel2.Location = new Point(303, 369);
            tableLayoutPanel2.Margin = new Padding(4, 5, 4, 5);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            tableLayoutPanel2.Size = new Size(1180, 375);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // pnlCourses
            // 
            pnlCourses.Controls.Add(lblCourses);
            pnlCourses.Controls.Add(btnCourses);
            pnlCourses.Dock = DockStyle.Fill;
            pnlCourses.Location = new Point(4, 5);
            pnlCourses.Margin = new Padding(4, 5, 4, 5);
            pnlCourses.Name = "pnlCourses";
            pnlCourses.Size = new Size(384, 334);
            pnlCourses.TabIndex = 3;
            // 
            // lblCourses
            // 
            lblCourses.BackColor = Color.FromArgb(64, 64, 64);
            lblCourses.Font = new Font("Goudy Old Style", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCourses.ForeColor = Color.RosyBrown;
            lblCourses.Location = new Point(24, 208);
            lblCourses.Margin = new Padding(4, 0, 4, 0);
            lblCourses.Name = "lblCourses";
            lblCourses.Size = new Size(363, 77);
            lblCourses.TabIndex = 1;
            lblCourses.Text = "Explore CS courses and study resourses";
            // 
            // btnCourses
            // 
            btnCourses.BackColor = Color.FromArgb(64, 64, 64);
            btnCourses.Dock = DockStyle.Fill;
            btnCourses.FlatStyle = FlatStyle.Popup;
            btnCourses.Font = new Font("Goudy Old Style", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCourses.ForeColor = SystemColors.HighlightText;
            btnCourses.Location = new Point(0, 0);
            btnCourses.Margin = new Padding(4, 5, 4, 5);
            btnCourses.Name = "btnCourses";
            btnCourses.Size = new Size(384, 334);
            btnCourses.TabIndex = 0;
            btnCourses.Text = "Courses";
            btnCourses.UseVisualStyleBackColor = false;
            btnCourses.Click += btnCourses_Click;
            btnCourses.MouseEnter += btnCourses_MouseEnter;
            btnCourses.MouseLeave += btnCourses_MouseLeave;
            // 
            // pnlTasks
            // 
            pnlTasks.Controls.Add(lblTasks);
            pnlTasks.Controls.Add(btnTasks);
            pnlTasks.Dock = DockStyle.Fill;
            pnlTasks.Location = new Point(396, 5);
            pnlTasks.Margin = new Padding(4, 5, 4, 5);
            pnlTasks.Name = "pnlTasks";
            pnlTasks.Size = new Size(406, 334);
            pnlTasks.TabIndex = 4;
            // 
            // lblTasks
            // 
            lblTasks.BackColor = Color.FromArgb(64, 64, 64);
            lblTasks.Font = new Font("Goudy Old Style", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTasks.ForeColor = Color.RosyBrown;
            lblTasks.Location = new Point(56, 208);
            lblTasks.Margin = new Padding(4, 0, 4, 0);
            lblTasks.Name = "lblTasks";
            lblTasks.Size = new Size(351, 77);
            lblTasks.TabIndex = 2;
            lblTasks.Text = "Track your assignments and deadlines";
            // 
            // btnTasks
            // 
            btnTasks.BackColor = Color.FromArgb(64, 64, 64);
            btnTasks.Dock = DockStyle.Fill;
            btnTasks.FlatStyle = FlatStyle.Popup;
            btnTasks.Font = new Font("Goudy Old Style", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTasks.ForeColor = SystemColors.ControlLightLight;
            btnTasks.Location = new Point(0, 0);
            btnTasks.Margin = new Padding(4, 5, 4, 5);
            btnTasks.Name = "btnTasks";
            btnTasks.Size = new Size(406, 334);
            btnTasks.TabIndex = 1;
            btnTasks.Text = "Tasks";
            btnTasks.UseVisualStyleBackColor = false;
            btnTasks.Click += btnTasks_Click;
            btnTasks.MouseEnter += btnTasks_MouseEnter;
            btnTasks.MouseLeave += btnTasks_MouseLeave;
            // 
            // pnlTips
            // 
            pnlTips.Controls.Add(lblTips);
            pnlTips.Controls.Add(btnTips);
            pnlTips.Dock = DockStyle.Fill;
            pnlTips.Location = new Point(810, 5);
            pnlTips.Margin = new Padding(4, 5, 4, 5);
            pnlTips.Name = "pnlTips";
            pnlTips.Size = new Size(366, 334);
            pnlTips.TabIndex = 5;
            // 
            // lblTips
            // 
            lblTips.BackColor = Color.FromArgb(64, 64, 64);
            lblTips.Font = new Font("Goudy Old Style", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTips.ForeColor = Color.RosyBrown;
            lblTips.Location = new Point(61, 208);
            lblTips.Margin = new Padding(4, 0, 4, 0);
            lblTips.Name = "lblTips";
            lblTips.Size = new Size(240, 35);
            lblTips.TabIndex = 3;
            lblTips.Text = "Study tips and hopful advice";
            // 
            // btnTips
            // 
            btnTips.BackColor = Color.FromArgb(64, 64, 64);
            btnTips.Dock = DockStyle.Fill;
            btnTips.FlatStyle = FlatStyle.Popup;
            btnTips.Font = new Font("Goudy Old Style", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTips.ForeColor = SystemColors.ControlLightLight;
            btnTips.Location = new Point(0, 0);
            btnTips.Margin = new Padding(4, 5, 4, 5);
            btnTips.Name = "btnTips";
            btnTips.Size = new Size(366, 334);
            btnTips.TabIndex = 2;
            btnTips.Text = "Tips";
            btnTips.UseVisualStyleBackColor = false;
            btnTips.Click += btnTips_Click;
            btnTips.MouseEnter += btnTips_MouseEnter;
            btnTips.MouseLeave += btnTips_MouseLeave;
            // 
            // lblWelcomeUser
            // 
            lblWelcomeUser.BackColor = SystemColors.Desktop;
            lblWelcomeUser.Font = new Font("Goudy Old Style", 24F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblWelcomeUser.ForeColor = SystemColors.ControlLightLight;
            lblWelcomeUser.Location = new Point(743, 123);
            lblWelcomeUser.Margin = new Padding(4, 0, 4, 0);
            lblWelcomeUser.Name = "lblWelcomeUser";
            lblWelcomeUser.Size = new Size(339, 63);
            lblWelcomeUser.TabIndex = 3;
            lblWelcomeUser.Text = "Welcoming";
            // 
            // lblQuestion
            // 
            lblQuestion.Font = new Font("Goudy Old Style", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblQuestion.ForeColor = SystemColors.GrayText;
            lblQuestion.Location = new Point(743, 208);
            lblQuestion.Margin = new Padding(4, 0, 4, 0);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(377, 35);
            lblQuestion.TabIndex = 4;
            lblQuestion.Text = "What would you like to do today?";
            // 
            // pnlTip
            // 
            pnlTip.BackColor = Color.Black;
            pnlTip.Controls.Add(lblTip);
            pnlTip.ForeColor = Color.WhiteSmoke;
            pnlTip.Location = new Point(523, 754);
            pnlTip.Margin = new Padding(4, 5, 4, 5);
            pnlTip.Name = "pnlTip";
            pnlTip.Size = new Size(776, 71);
            pnlTip.TabIndex = 5;
            // 
            // lblTip
            // 
            lblTip.Font = new Font("Goudy Old Style", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTip.ForeColor = SystemColors.ControlLightLight;
            lblTip.Location = new Point(17, 22);
            lblTip.Margin = new Padding(4, 0, 4, 0);
            lblTip.Name = "lblTip";
            lblTip.Size = new Size(732, 65);
            lblTip.TabIndex = 0;
            lblTip.Text = "💡Tip of the day: Google your errors before asking — it's a skill!";
            // 
            // contentPanel
            // 
            contentPanel.BackColor = SystemColors.Desktop;
            contentPanel.Controls.Add(pnlTip);
            contentPanel.Controls.Add(lblQuestion);
            contentPanel.Controls.Add(lblWelcomeUser);
            contentPanel.Controls.Add(tableLayoutPanel2);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.ForeColor = Color.Transparent;
            contentPanel.Location = new Point(0, 172);
            contentPanel.Margin = new Padding(4, 5, 4, 5);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(1552, 783);
            contentPanel.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(1552, 955);
            Controls.Add(contentPanel);
            Controls.Add(headerPanel);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 5, 4, 5);
            Name = "MainForm";
            Text = "Form1";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            headerPanel.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            pnlCourses.ResumeLayout(false);
            pnlTasks.ResumeLayout(false);
            pnlTips.ResumeLayout(false);
            pnlTip.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label circle;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel pnlCourses;
        private System.Windows.Forms.Label lblCourses;
        private System.Windows.Forms.Button btnCourses;
        private System.Windows.Forms.Panel pnlTasks;
        private System.Windows.Forms.Label lblTasks;
        private System.Windows.Forms.Button btnTasks;
        private System.Windows.Forms.Panel pnlTips;
        private System.Windows.Forms.Label lblTips;
        private System.Windows.Forms.Button btnTips;
        private System.Windows.Forms.Label lblWelcomeUser;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Panel pnlTip;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel contentPanel;
    }
}

