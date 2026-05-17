namespace StartSmart
{
    partial class Tips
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
            tabControl = new TabControl();
            Tip = new TabPage();
            pnlAddTip = new Panel();
            label1 = new Label();
            btnEditTip = new Button();
            button2 = new Button();
            btnAddTip = new Button();
            cmbCategory = new ComboBox();
            txtTip = new TextBox();
            listBoxTips = new ListBox();
            Resorces = new TabPage();
            pnlAddResource = new Panel();
            label3 = new Label();
            label2 = new Label();
            btnEditRes = new Button();
            button1 = new Button();
            btnAddRes = new Button();
            txtResName = new TextBox();
            txtResURL = new TextBox();
            listBoxResources = new ListBox();
            tabControl.SuspendLayout();
            Tip.SuspendLayout();
            pnlAddTip.SuspendLayout();
            Resorces.SuspendLayout();
            pnlAddResource.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(Tip);
            tabControl.Controls.Add(Resorces);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Tahoma", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabControl.Location = new Point(0, 0);
            tabControl.Margin = new Padding(4, 5, 4, 5);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1260, 660);
            tabControl.TabIndex = 0;
            // 
            // Tip
            // 
            Tip.Controls.Add(pnlAddTip);
            Tip.Controls.Add(listBoxTips);
            Tip.Location = new Point(4, 28);
            Tip.Margin = new Padding(4, 5, 4, 5);
            Tip.Name = "Tip";
            Tip.Padding = new Padding(4, 5, 4, 5);
            Tip.Size = new Size(1252, 628);
            Tip.TabIndex = 0;
            Tip.Text = "💡 Tips";
            Tip.UseVisualStyleBackColor = true;
            // 
            // pnlAddTip
            // 
            pnlAddTip.Controls.Add(label1);
            pnlAddTip.Controls.Add(btnEditTip);
            pnlAddTip.Controls.Add(button2);
            pnlAddTip.Controls.Add(btnAddTip);
            pnlAddTip.Controls.Add(cmbCategory);
            pnlAddTip.Controls.Add(txtTip);
            pnlAddTip.Dock = DockStyle.Bottom;
            pnlAddTip.Location = new Point(4, 352);
            pnlAddTip.Margin = new Padding(4, 5, 4, 5);
            pnlAddTip.Name = "pnlAddTip";
            pnlAddTip.Size = new Size(1244, 271);
            pnlAddTip.TabIndex = 1;
            // 
            // label1
            // 
            label1.Enabled = false;
            label1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(103, 40);
            label1.Name = "label1";
            label1.Size = new Size(269, 38);
            label1.TabIndex = 6;
            label1.Text = "Enter your tip here : ";
            // 
            // btnEditTip
            // 
            btnEditTip.Font = new Font("Goudy Old Style", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEditTip.Location = new Point(397, 149);
            btnEditTip.Margin = new Padding(4, 5, 4, 5);
            btnEditTip.Name = "btnEditTip";
            btnEditTip.Size = new Size(132, 55);
            btnEditTip.TabIndex = 5;
            btnEditTip.Text = "Edit";
            btnEditTip.UseVisualStyleBackColor = true;
            btnEditTip.Click += btnEditTip_Click;
            // 
            // button2
            // 
            button2.Location = new Point(571, 149);
            button2.Margin = new Padding(4, 5, 4, 5);
            button2.Name = "button2";
            button2.Size = new Size(132, 55);
            button2.TabIndex = 4;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnDeleteTip_Click;
            // 
            // btnAddTip
            // 
            btnAddTip.Font = new Font("Goudy Old Style", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddTip.Location = new Point(213, 149);
            btnAddTip.Margin = new Padding(4, 5, 4, 5);
            btnAddTip.Name = "btnAddTip";
            btnAddTip.Size = new Size(132, 55);
            btnAddTip.TabIndex = 2;
            btnAddTip.Text = "Add";
            btnAddTip.UseVisualStyleBackColor = true;
            btnAddTip.Click += btnAddTip_Click;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Study", "Programming", "Time" });
            cmbCategory.Location = new Point(896, 83);
            cmbCategory.Margin = new Padding(4, 5, 4, 5);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(271, 27);
            cmbCategory.TabIndex = 1;
            cmbCategory.Text = "Study";
            // 
            // txtTip
            // 
            txtTip.Location = new Point(103, 83);
            txtTip.Margin = new Padding(4, 5, 4, 5);
            txtTip.Name = "txtTip";
            txtTip.Size = new Size(700, 27);
            txtTip.TabIndex = 0;
            // 
            // listBoxTips
            // 
            listBoxTips.Dock = DockStyle.Top;
            listBoxTips.Font = new Font("Goudy Old Style", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBoxTips.FormattingEnabled = true;
            listBoxTips.Location = new Point(4, 5);
            listBoxTips.Margin = new Padding(4, 5, 4, 5);
            listBoxTips.Name = "listBoxTips";
            listBoxTips.Size = new Size(1244, 625);
            listBoxTips.TabIndex = 0;
            // 
            // Resorces
            // 
            Resorces.Controls.Add(pnlAddResource);
            Resorces.Controls.Add(listBoxResources);
            Resorces.Font = new Font("Goudy Old Style", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Resorces.Location = new Point(4, 28);
            Resorces.Margin = new Padding(4, 5, 4, 5);
            Resorces.Name = "Resorces";
            Resorces.Padding = new Padding(4, 5, 4, 5);
            Resorces.Size = new Size(1252, 628);
            Resorces.TabIndex = 1;
            Resorces.Text = "🔗 Resources";
            Resorces.UseVisualStyleBackColor = true;
            // 
            // pnlAddResource
            // 
            pnlAddResource.Controls.Add(label3);
            pnlAddResource.Controls.Add(label2);
            pnlAddResource.Controls.Add(btnEditRes);
            pnlAddResource.Controls.Add(button1);
            pnlAddResource.Controls.Add(btnAddRes);
            pnlAddResource.Controls.Add(txtResName);
            pnlAddResource.Controls.Add(txtResURL);
            pnlAddResource.Dock = DockStyle.Bottom;
            pnlAddResource.Location = new Point(4, 352);
            pnlAddResource.Margin = new Padding(4, 5, 4, 5);
            pnlAddResource.Name = "pnlAddResource";
            pnlAddResource.Size = new Size(1244, 271);
            pnlAddResource.TabIndex = 1;
            pnlAddResource.Paint += pnlAddResource_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkRed;
            label3.Location = new Point(782, 56);
            label3.Name = "label3";
            label3.Size = new Size(61, 25);
            label3.TabIndex = 10;
            label3.Text = "URL";
            // 
            // label2
            // 
            label2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(81, 56);
            label2.Name = "label2";
            label2.Size = new Size(165, 36);
            label2.TabIndex = 9;
            label2.Text = "Site name : ";
            // 
            // btnEditRes
            // 
            btnEditRes.Font = new Font("Goudy Old Style", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEditRes.Location = new Point(363, 149);
            btnEditRes.Margin = new Padding(4, 5, 4, 5);
            btnEditRes.Name = "btnEditRes";
            btnEditRes.Size = new Size(132, 55);
            btnEditRes.TabIndex = 8;
            btnEditRes.Text = "Edit";
            btnEditRes.UseVisualStyleBackColor = true;
            btnEditRes.Click += btnEditRes_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Goudy Old Style", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(567, 149);
            button1.Margin = new Padding(4, 5, 4, 5);
            button1.Name = "button1";
            button1.Size = new Size(132, 55);
            button1.TabIndex = 7;
            button1.Text = "Delete";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnDeleteRes_Click;
            // 
            // btnAddRes
            // 
            btnAddRes.Font = new Font("Goudy Old Style", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddRes.Location = new Point(168, 149);
            btnAddRes.Margin = new Padding(4, 5, 4, 5);
            btnAddRes.Name = "btnAddRes";
            btnAddRes.Size = new Size(132, 55);
            btnAddRes.TabIndex = 2;
            btnAddRes.Text = "Add";
            btnAddRes.UseVisualStyleBackColor = true;
            btnAddRes.Click += btnAddRes_Click;
            // 
            // txtResName
            // 
            txtResName.Font = new Font("Tahoma", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtResName.ForeColor = Color.Black;
            txtResName.Location = new Point(81, 97);
            txtResName.Margin = new Padding(4, 5, 4, 5);
            txtResName.Name = "txtResName";
            txtResName.Size = new Size(661, 27);
            txtResName.TabIndex = 1;
            // 
            // txtResURL
            // 
            txtResURL.Font = new Font("Tahoma", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtResURL.ForeColor = Color.Black;
            txtResURL.Location = new Point(782, 97);
            txtResURL.Margin = new Padding(4, 5, 4, 5);
            txtResURL.Name = "txtResURL";
            txtResURL.Size = new Size(453, 27);
            txtResURL.TabIndex = 0;
            // 
            // listBoxResources
            // 
            listBoxResources.Dock = DockStyle.Top;
            listBoxResources.Font = new Font("Goudy Old Style", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBoxResources.FormattingEnabled = true;
            listBoxResources.Location = new Point(4, 5);
            listBoxResources.Margin = new Padding(4, 5, 4, 5);
            listBoxResources.Name = "listBoxResources";
            listBoxResources.Size = new Size(1244, 625);
            listBoxResources.TabIndex = 0;
            // 
            // Tips
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1260, 660);
            Controls.Add(tabControl);
            ForeColor = Color.Black;
            Margin = new Padding(4, 5, 4, 5);
            Name = "Tips";
            Text = "Tips";
            tabControl.ResumeLayout(false);
            Tip.ResumeLayout(false);
            pnlAddTip.ResumeLayout(false);
            pnlAddTip.PerformLayout();
            Resorces.ResumeLayout(false);
            pnlAddResource.ResumeLayout(false);
            pnlAddResource.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage Tip;
        private System.Windows.Forms.TabPage Resorces;
        private System.Windows.Forms.ListBox listBoxTips;
        private System.Windows.Forms.Panel pnlAddTip;
        private System.Windows.Forms.Button btnAddTip;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.TextBox txtTip;
        private System.Windows.Forms.Panel pnlAddResource;
        private System.Windows.Forms.TextBox txtResName;
        private System.Windows.Forms.TextBox txtResURL;
        private System.Windows.Forms.ListBox listBoxResources;
        private System.Windows.Forms.Button btnAddRes;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnEditTip;
        private System.Windows.Forms.Button btnEditRes;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}