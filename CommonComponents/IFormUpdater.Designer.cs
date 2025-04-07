namespace Common.Components
{
    partial class IFormUpdater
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IFormUpdater));
            this.btnStartUpdate = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label8 = new System.Windows.Forms.Label();
            this.txtNewPgmVer = new System.Windows.Forms.TextBox();
            this.txtUpdateURL = new System.Windows.Forms.TextBox();
            this.txtUpdateSource = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMainPgmVer = new System.Windows.Forms.TextBox();
            this.txtMainPgmName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtChangeLog = new System.Windows.Forms.RichTextBox();
            this.txtToolLog = new System.Windows.Forms.RichTextBox();
            this.btnCheckUpdate = new System.Windows.Forms.Button();
            this.btnTest = new System.Windows.Forms.Button();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.btnOpenReleasePage = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnStartUpdate
            // 
            this.btnStartUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStartUpdate.Enabled = false;
            this.btnStartUpdate.Location = new System.Drawing.Point(550, 247);
            this.btnStartUpdate.Margin = new System.Windows.Forms.Padding(0);
            this.btnStartUpdate.Name = "btnStartUpdate";
            this.btnStartUpdate.Size = new System.Drawing.Size(75, 25);
            this.btnStartUpdate.TabIndex = 0;
            this.btnStartUpdate.Text = "开始更新";
            this.btnStartUpdate.UseVisualStyleBackColor = true;
            this.btnStartUpdate.Click += new System.EventHandler(this.btnStartUpdate_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 3);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "主程序名称：";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 5;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.label8, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.txtNewPgmVer, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtUpdateURL, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.txtUpdateSource, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtMainPgmVer, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtMainPgmName, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label4, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label2, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.label5, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.label6, 4, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtChangeLog, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.txtToolLog, 3, 3);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(9, 9);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 8;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(616, 235);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Location = new System.Drawing.Point(3, 90);
            this.label8.Margin = new System.Windows.Forms.Padding(3);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(85, 23);
            this.label8.TabIndex = 13;
            this.label8.Text = "升级改动：";
            // 
            // txtNewPgmVer
            // 
            this.txtNewPgmVer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNewPgmVer.Location = new System.Drawing.Point(402, 32);
            this.txtNewPgmVer.Name = "txtNewPgmVer";
            this.txtNewPgmVer.ReadOnly = true;
            this.txtNewPgmVer.Size = new System.Drawing.Size(102, 21);
            this.txtNewPgmVer.TabIndex = 10;
            // 
            // txtUpdateURL
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.txtUpdateURL, 4);
            this.txtUpdateURL.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUpdateURL.Location = new System.Drawing.Point(94, 61);
            this.txtUpdateURL.Name = "txtUpdateURL";
            this.txtUpdateURL.ReadOnly = true;
            this.txtUpdateURL.Size = new System.Drawing.Size(519, 21);
            this.txtUpdateURL.TabIndex = 8;
            // 
            // txtUpdateSource
            // 
            this.txtUpdateSource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUpdateSource.Location = new System.Drawing.Point(94, 32);
            this.txtUpdateSource.Name = "txtUpdateSource";
            this.txtUpdateSource.ReadOnly = true;
            this.txtUpdateSource.Size = new System.Drawing.Size(211, 21);
            this.txtUpdateSource.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(3, 32);
            this.label3.Margin = new System.Windows.Forms.Padding(3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 23);
            this.label3.TabIndex = 5;
            this.label3.Text = "升级源：";
            // 
            // txtMainPgmVer
            // 
            this.txtMainPgmVer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMainPgmVer.Location = new System.Drawing.Point(402, 3);
            this.txtMainPgmVer.Name = "txtMainPgmVer";
            this.txtMainPgmVer.ReadOnly = true;
            this.txtMainPgmVer.Size = new System.Drawing.Size(102, 21);
            this.txtMainPgmVer.TabIndex = 4;
            // 
            // txtMainPgmName
            // 
            this.txtMainPgmName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMainPgmName.Location = new System.Drawing.Point(94, 3);
            this.txtMainPgmName.Name = "txtMainPgmName";
            this.txtMainPgmName.ReadOnly = true;
            this.txtMainPgmName.Size = new System.Drawing.Size(211, 21);
            this.txtMainPgmName.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(3, 61);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 23);
            this.label4.TabIndex = 7;
            this.label4.Text = "升级URL：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(311, 3);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "主程序版本：";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(311, 32);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 23);
            this.label5.TabIndex = 9;
            this.label5.Text = "新程序版本：";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(510, 32);
            this.label6.Margin = new System.Windows.Forms.Padding(3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 23);
            this.label6.TabIndex = 11;
            this.label6.Text = "(有新版本可用!)";
            this.label6.Visible = false;
            // 
            // txtChangeLog
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.txtChangeLog, 2);
            this.txtChangeLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtChangeLog.Location = new System.Drawing.Point(91, 87);
            this.txtChangeLog.Margin = new System.Windows.Forms.Padding(0);
            this.txtChangeLog.Name = "txtChangeLog";
            this.txtChangeLog.ReadOnly = true;
            this.tableLayoutPanel1.SetRowSpan(this.txtChangeLog, 5);
            this.txtChangeLog.Size = new System.Drawing.Size(308, 148);
            this.txtChangeLog.TabIndex = 14;
            this.txtChangeLog.Text = "";
            // 
            // txtToolLog
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.txtToolLog, 2);
            this.txtToolLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtToolLog.Location = new System.Drawing.Point(399, 87);
            this.txtToolLog.Margin = new System.Windows.Forms.Padding(0);
            this.txtToolLog.Name = "txtToolLog";
            this.txtToolLog.ReadOnly = true;
            this.tableLayoutPanel1.SetRowSpan(this.txtToolLog, 5);
            this.txtToolLog.Size = new System.Drawing.Size(217, 148);
            this.txtToolLog.TabIndex = 15;
            this.txtToolLog.Text = "";
            // 
            // btnCheckUpdate
            // 
            this.btnCheckUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCheckUpdate.Location = new System.Drawing.Point(475, 247);
            this.btnCheckUpdate.Margin = new System.Windows.Forms.Padding(0);
            this.btnCheckUpdate.Name = "btnCheckUpdate";
            this.btnCheckUpdate.Size = new System.Drawing.Size(75, 25);
            this.btnCheckUpdate.TabIndex = 3;
            this.btnCheckUpdate.Text = "检查更新";
            this.btnCheckUpdate.UseVisualStyleBackColor = true;
            this.btnCheckUpdate.Click += new System.EventHandler(this.btnCheckUpdate_Click);
            // 
            // btnTest
            // 
            this.btnTest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTest.Location = new System.Drawing.Point(199, 247);
            this.btnTest.Margin = new System.Windows.Forms.Padding(0);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(75, 25);
            this.btnTest.TabIndex = 4;
            this.btnTest.Text = "测试按钮";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // btnClearLog
            // 
            this.btnClearLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearLog.Location = new System.Drawing.Point(400, 247);
            this.btnClearLog.Margin = new System.Windows.Forms.Padding(0);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(75, 25);
            this.btnClearLog.TabIndex = 5;
            this.btnClearLog.Text = "清空日志";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
            // 
            // btnOpenReleasePage
            // 
            this.btnOpenReleasePage.Location = new System.Drawing.Point(277, 247);
            this.btnOpenReleasePage.Name = "btnOpenReleasePage";
            this.btnOpenReleasePage.Size = new System.Drawing.Size(120, 25);
            this.btnOpenReleasePage.TabIndex = 16;
            this.btnOpenReleasePage.Text = "访问程序发布页面";
            this.btnOpenReleasePage.UseVisualStyleBackColor = true;
            this.btnOpenReleasePage.Click += new System.EventHandler(this.btnOpenReleasePage_Click);
            // 
            // IFormUpdater
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(634, 281);
            this.Controls.Add(this.btnClearLog);
            this.Controls.Add(this.btnTest);
            this.Controls.Add(this.btnCheckUpdate);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.btnStartUpdate);
            this.Controls.Add(this.btnOpenReleasePage);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "IFormUpdater";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "通用程序升级工具";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.IFormUpdater_FormClosing);
            this.Load += new System.EventHandler(this.IFormUpdater_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnStartUpdate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox txtMainPgmName;
        private System.Windows.Forms.Button btnCheckUpdate;
        private System.Windows.Forms.TextBox txtMainPgmVer;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtUpdateSource;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtUpdateURL;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtNewPgmVer;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.RichTextBox txtChangeLog;
        private System.Windows.Forms.RichTextBox txtToolLog;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.Button btnOpenReleasePage;
    }
}