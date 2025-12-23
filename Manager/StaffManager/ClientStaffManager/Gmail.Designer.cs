using System.Windows.Forms;

namespace ClientStaffManager
{
    partial class Gmail
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private GroupBox groupBoxSend;
        private ComboBox cboNhanVien;
        private Label label1;
        private TextBox txtToEmail;
        private Label label2;
        private TextBox txtSubject;
        private Label label3;
        private RichTextBox txtBody;
        private Label label4;
        private CheckBox chkIsHtml;
        private Button btnSend;
        private Button btnClear;
        private Button btnReloadNhanVien;
        private Button btnSendAll;
        private Button btnTemplateResign;      // Mẫu nghỉ việc
        private Button btnTemplatePromotion;   // Mẫu thăng chức
        private GroupBox groupBoxHistory;
        private DataGridView dgvEmails;
        private Button btnRefreshEmails;
        private CheckBox chkLocTheoNhanVien;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel toolStripStatusLabel1;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Gmail));
            this.lblTitle = new System.Windows.Forms.Label();
            this.groupBoxSend = new System.Windows.Forms.GroupBox();
            this.btnReloadNhanVien = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSendAll = new System.Windows.Forms.Button();
            this.btnSend = new System.Windows.Forms.Button();
            this.btnTemplatePromotion = new System.Windows.Forms.Button();
            this.btnTemplateResign = new System.Windows.Forms.Button();
            this.chkIsHtml = new System.Windows.Forms.CheckBox();
            this.txtBody = new System.Windows.Forms.RichTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSubject = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtToEmail = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxHistory = new System.Windows.Forms.GroupBox();
            this.chkLocTheoNhanVien = new System.Windows.Forms.CheckBox();
            this.btnRefreshEmails = new System.Windows.Forms.Button();
            this.dgvEmails = new System.Windows.Forms.DataGridView();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.groupBoxSend.SuspendLayout();
            this.groupBoxHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmails)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(139, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(339, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "GỬI EMAIL THÔNG BÁO NHÂN VIÊN";
            // 
            // groupBoxSend
            // 
            this.groupBoxSend.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxSend.Controls.Add(this.btnReloadNhanVien);
            this.groupBoxSend.Controls.Add(this.btnClear);
            this.groupBoxSend.Controls.Add(this.btnSendAll);
            this.groupBoxSend.Controls.Add(this.btnSend);
            this.groupBoxSend.Controls.Add(this.btnTemplatePromotion);
            this.groupBoxSend.Controls.Add(this.btnTemplateResign);
            this.groupBoxSend.Controls.Add(this.chkIsHtml);
            this.groupBoxSend.Controls.Add(this.txtBody);
            this.groupBoxSend.Controls.Add(this.label4);
            this.groupBoxSend.Controls.Add(this.txtSubject);
            this.groupBoxSend.Controls.Add(this.label3);
            this.groupBoxSend.Controls.Add(this.txtToEmail);
            this.groupBoxSend.Controls.Add(this.label2);
            this.groupBoxSend.Controls.Add(this.cboNhanVien);
            this.groupBoxSend.Controls.Add(this.label1);
            this.groupBoxSend.Location = new System.Drawing.Point(14, 41);
            this.groupBoxSend.Name = "groupBoxSend";
            this.groupBoxSend.Size = new System.Drawing.Size(648, 199);
            this.groupBoxSend.TabIndex = 1;
            this.groupBoxSend.TabStop = false;
            this.groupBoxSend.Text = "Thông tin email";
            // 
            // btnReloadNhanVien
            // 
            this.btnReloadNhanVien.Location = new System.Drawing.Point(468, 19);
            this.btnReloadNhanVien.Name = "btnReloadNhanVien";
            this.btnReloadNhanVien.Size = new System.Drawing.Size(81, 20);
            this.btnReloadNhanVien.TabIndex = 11;
            this.btnReloadNhanVien.Text = "Tải lại NV";
            this.btnReloadNhanVien.UseVisualStyleBackColor = true;
            this.btnReloadNhanVien.Click += new System.EventHandler(this.btnReloadNhanVien_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(555, 167);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(83, 24);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Xóa nội dung";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSendAll
            // 
            this.btnSendAll.Location = new System.Drawing.Point(419, 167);
            this.btnSendAll.Name = "btnSendAll";
            this.btnSendAll.Size = new System.Drawing.Size(64, 24);
            this.btnSendAll.TabIndex = 9;
            this.btnSendAll.Text = "Gửi tất cả";
            this.btnSendAll.UseVisualStyleBackColor = true;
            this.btnSendAll.Click += new System.EventHandler(this.btnSendAll_Click);
            // 
            // btnSend
            // 
            this.btnSend.Location = new System.Drawing.Point(489, 167);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(60, 24);
            this.btnSend.TabIndex = 8;
            this.btnSend.Text = "Gửi";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // btnTemplatePromotion
            // 
            this.btnTemplatePromotion.Location = new System.Drawing.Point(316, 169);
            this.btnTemplatePromotion.Name = "btnTemplatePromotion";
            this.btnTemplatePromotion.Size = new System.Drawing.Size(97, 24);
            this.btnTemplatePromotion.TabIndex = 7;
            this.btnTemplatePromotion.Text = "Mẫu thăng chức";
            this.btnTemplatePromotion.UseVisualStyleBackColor = true;
            this.btnTemplatePromotion.Click += new System.EventHandler(this.btnTemplatePromotion_Click);
            // 
            // btnTemplateResign
            // 
            this.btnTemplateResign.Location = new System.Drawing.Point(223, 167);
            this.btnTemplateResign.Name = "btnTemplateResign";
            this.btnTemplateResign.Size = new System.Drawing.Size(85, 24);
            this.btnTemplateResign.TabIndex = 6;
            this.btnTemplateResign.Text = "Mẫu nghỉ việc";
            this.btnTemplateResign.UseVisualStyleBackColor = true;
            this.btnTemplateResign.Click += new System.EventHandler(this.btnTemplateResign_Click);
            // 
            // chkIsHtml
            // 
            this.chkIsHtml.AutoSize = true;
            this.chkIsHtml.Location = new System.Drawing.Point(79, 172);
            this.chkIsHtml.Name = "chkIsHtml";
            this.chkIsHtml.Size = new System.Drawing.Size(138, 17);
            this.chkIsHtml.TabIndex = 5;
            this.chkIsHtml.Text = "Nội dung ở dạng HTML";
            this.chkIsHtml.UseVisualStyleBackColor = true;
            // 
            // txtBody
            // 
            this.txtBody.Location = new System.Drawing.Point(79, 90);
            this.txtBody.Name = "txtBody";
            this.txtBody.Size = new System.Drawing.Size(559, 72);
            this.txtBody.TabIndex = 4;
            this.txtBody.Text = "";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 90);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Nội dung:";
            // 
            // txtSubject
            // 
            this.txtSubject.Location = new System.Drawing.Point(79, 65);
            this.txtSubject.Name = "txtSubject";
            this.txtSubject.Size = new System.Drawing.Size(559, 20);
            this.txtSubject.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 68);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "Tiêu đề:";
            // 
            // txtToEmail
            // 
            this.txtToEmail.Location = new System.Drawing.Point(79, 42);
            this.txtToEmail.Name = "txtToEmail";
            this.txtToEmail.Size = new System.Drawing.Size(470, 20);
            this.txtToEmail.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Email nhận:";
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(79, 19);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(385, 21);
            this.cboNhanVien.TabIndex = 0;
            this.cboNhanVien.SelectedIndexChanged += new System.EventHandler(this.cboNhanVien_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nhân viên:";
            // 
            // groupBoxHistory
            // 
            this.groupBoxHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxHistory.Controls.Add(this.chkLocTheoNhanVien);
            this.groupBoxHistory.Controls.Add(this.btnRefreshEmails);
            this.groupBoxHistory.Controls.Add(this.dgvEmails);
            this.groupBoxHistory.Location = new System.Drawing.Point(14, 245);
            this.groupBoxHistory.Name = "groupBoxHistory";
            this.groupBoxHistory.Size = new System.Drawing.Size(648, 191);
            this.groupBoxHistory.TabIndex = 2;
            this.groupBoxHistory.TabStop = false;
            this.groupBoxHistory.Text = "Lịch sử email";
            // 
            // chkLocTheoNhanVien
            // 
            this.chkLocTheoNhanVien.AutoSize = true;
            this.chkLocTheoNhanVien.Location = new System.Drawing.Point(18, 19);
            this.chkLocTheoNhanVien.Name = "chkLocTheoNhanVien";
            this.chkLocTheoNhanVien.Size = new System.Drawing.Size(118, 17);
            this.chkLocTheoNhanVien.TabIndex = 2;
            this.chkLocTheoNhanVien.Text = "Lọc theo nhân viên";
            this.chkLocTheoNhanVien.UseVisualStyleBackColor = true;
            // 
            // btnRefreshEmails
            // 
            this.btnRefreshEmails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshEmails.Location = new System.Drawing.Point(566, 16);
            this.btnRefreshEmails.Name = "btnRefreshEmails";
            this.btnRefreshEmails.Size = new System.Drawing.Size(72, 23);
            this.btnRefreshEmails.TabIndex = 1;
            this.btnRefreshEmails.Text = "Tải lại";
            this.btnRefreshEmails.UseVisualStyleBackColor = true;
            this.btnRefreshEmails.Click += new System.EventHandler(this.btnRefreshEmails_Click);
            // 
            // dgvEmails
            // 
            this.dgvEmails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvEmails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmails.Location = new System.Drawing.Point(18, 44);
            this.dgvEmails.Name = "dgvEmails";
            this.dgvEmails.RowTemplate.Height = 25;
            this.dgvEmails.Size = new System.Drawing.Size(620, 133);
            this.dgvEmails.TabIndex = 0;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 444);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 12, 0);
            this.statusStrip1.Size = new System.Drawing.Size(672, 22);
            this.statusStrip1.TabIndex = 4;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(54, 17);
            this.lblStatus.Text = "Sẵn sàng";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(118, 17);
            this.toolStripStatusLabel1.Text = "toolStripStatusLabel1";
            // 
            // Gmail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(672, 466);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.groupBoxHistory);
            this.Controls.Add(this.groupBoxSend);
            this.Controls.Add(this.lblTitle);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(688, 505);
            this.Name = "Gmail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gửi email thông báo";
            this.Load += new System.EventHandler(this.Gmail_Load);
            this.groupBoxSend.ResumeLayout(false);
            this.groupBoxSend.PerformLayout();
            this.groupBoxHistory.ResumeLayout(false);
            this.groupBoxHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmails)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}
