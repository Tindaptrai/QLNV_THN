using System.Windows.Forms.DataVisualization.Charting;

namespace ClientStaffManager
{
    partial class btnExportAllExcel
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
        /// Thiết kế giao diện.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(btnExportAllExcel));
            this.button7 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnApplyFilter = new System.Windows.Forms.Button();
            this.panelEmployee = new System.Windows.Forms.Panel();
            this.txtEmployeeId = new System.Windows.Forms.TextBox();
            this.lblEmployeeTitle = new System.Windows.Forms.Label();
            this.panelStatisticType = new System.Windows.Forms.Panel();
            this.cboStatisticType = new System.Windows.Forms.ComboBox();
            this.lblStatisticType = new System.Windows.Forms.Label();
            this.chartBar = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartPie = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelTotal = new System.Windows.Forms.Panel();
            this.lblTotalSummary = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.panelNotes = new System.Windows.Forms.Panel();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.panelEmployee.SuspendLayout();
            this.panelStatisticType.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPie)).BeginInit();
            this.panelTotal.SuspendLayout();
            this.panelNotes.SuspendLayout();
            this.SuspendLayout();
            // 
            // button7
            // 
            this.button7.Font = new System.Drawing.Font("Times New Roman", 14.25F);
            this.button7.Location = new System.Drawing.Point(26, 434);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(176, 43);
            this.button7.TabIndex = 6;
            this.button7.Text = "button7";
            this.button7.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            this.button6.Font = new System.Drawing.Font("Times New Roman", 14.25F);
            this.button6.Location = new System.Drawing.Point(26, 361);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(176, 43);
            this.button6.TabIndex = 5;
            this.button6.Text = "button6";
            this.button6.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("Times New Roman", 14.25F);
            this.button5.Location = new System.Drawing.Point(26, 289);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(176, 43);
            this.button5.TabIndex = 4;
            this.button5.Text = "Thống Kê";
            this.button5.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Times New Roman", 14.25F);
            this.button4.Location = new System.Drawing.Point(26, 215);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(176, 43);
            this.button4.TabIndex = 3;
            this.button4.Text = "Gmail";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Times New Roman", 14.25F);
            this.button2.Location = new System.Drawing.Point(26, 68);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(176, 43);
            this.button2.TabIndex = 1;
            this.button2.Text = "Nhân Viên";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.button1.ForeColor = System.Drawing.Color.Red;
            this.button1.Location = new System.Drawing.Point(31, 604);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(171, 33);
            this.button1.TabIndex = 0;
            this.button1.Text = "Log Out";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(145, 40);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "Thống kê";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Location = new System.Drawing.Point(174, 17);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(224, 20);
            this.dtpFrom.TabIndex = 4;
            this.dtpFrom.ValueChanged += new System.EventHandler(this.dtpFrom_ValueChanged);
            // 
            // dtpTo
            // 
            this.dtpTo.Location = new System.Drawing.Point(420, 17);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(224, 20);
            this.dtpTo.TabIndex = 5;
            // 
            // btnApplyFilter
            // 
            this.btnApplyFilter.Font = new System.Drawing.Font("Times New Roman", 9.75F);
            this.btnApplyFilter.Location = new System.Drawing.Point(827, 12);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(66, 34);
            this.btnApplyFilter.TabIndex = 6;
            this.btnApplyFilter.Text = "OK";
            this.btnApplyFilter.UseVisualStyleBackColor = true;
            this.btnApplyFilter.Click += new System.EventHandler(this.btnApplyFilter_Click);
            // 
            // panelEmployee
            // 
            this.panelEmployee.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelEmployee.Controls.Add(this.txtEmployeeId);
            this.panelEmployee.Controls.Add(this.lblEmployeeTitle);
            this.panelEmployee.Location = new System.Drawing.Point(15, 69);
            this.panelEmployee.Name = "panelEmployee";
            this.panelEmployee.Size = new System.Drawing.Size(383, 75);
            this.panelEmployee.TabIndex = 12;
            // 
            // txtEmployeeId
            // 
            this.txtEmployeeId.Location = new System.Drawing.Point(22, 38);
            this.txtEmployeeId.Name = "txtEmployeeId";
            this.txtEmployeeId.Size = new System.Drawing.Size(343, 20);
            this.txtEmployeeId.TabIndex = 1;
            // 
            // lblEmployeeTitle
            // 
            this.lblEmployeeTitle.AutoSize = true;
            this.lblEmployeeTitle.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.lblEmployeeTitle.Location = new System.Drawing.Point(140, 6);
            this.lblEmployeeTitle.Name = "lblEmployeeTitle";
            this.lblEmployeeTitle.Size = new System.Drawing.Size(90, 19);
            this.lblEmployeeTitle.TabIndex = 0;
            this.lblEmployeeTitle.Text = "Mã nhân viên";
            // 
            // panelStatisticType
            // 
            this.panelStatisticType.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelStatisticType.Controls.Add(this.cboStatisticType);
            this.panelStatisticType.Controls.Add(this.lblStatisticType);
            this.panelStatisticType.Location = new System.Drawing.Point(420, 69);
            this.panelStatisticType.Name = "panelStatisticType";
            this.panelStatisticType.Size = new System.Drawing.Size(383, 75);
            this.panelStatisticType.TabIndex = 13;
            // 
            // cboStatisticType
            // 
            this.cboStatisticType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatisticType.FormattingEnabled = true;
            this.cboStatisticType.Location = new System.Drawing.Point(22, 38);
            this.cboStatisticType.Name = "cboStatisticType";
            this.cboStatisticType.Size = new System.Drawing.Size(343, 21);
            this.cboStatisticType.TabIndex = 1;
            this.cboStatisticType.SelectedIndexChanged += new System.EventHandler(this.cboStatisticType_SelectedIndexChanged);
            // 
            // lblStatisticType
            // 
            this.lblStatisticType.AutoSize = true;
            this.lblStatisticType.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.lblStatisticType.Location = new System.Drawing.Point(144, 6);
            this.lblStatisticType.Name = "lblStatisticType";
            this.lblStatisticType.Size = new System.Drawing.Size(92, 19);
            this.lblStatisticType.TabIndex = 0;
            this.lblStatisticType.Text = "Loại thống kê";
            // 
            // chartBar
            // 
            chartArea1.Name = "ChartArea1";
            this.chartBar.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartBar.Legends.Add(legend1);
            this.chartBar.Location = new System.Drawing.Point(15, 183);
            this.chartBar.Name = "chartBar";
            series1.BorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.NotSet;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = " ";
            this.chartBar.Series.Add(series1);
            this.chartBar.Size = new System.Drawing.Size(739, 300);
            this.chartBar.TabIndex = 14;
            this.chartBar.Text = "chartBar";
            // 
            // chartPie
            // 
            this.chartPie.CausesValidation = false;
            chartArea2.Name = "ChartArea1";
            this.chartPie.ChartAreas.Add(chartArea2);
            this.chartPie.Cursor = System.Windows.Forms.Cursors.No;
            legend2.Name = "Legend1";
            this.chartPie.Legends.Add(legend2);
            this.chartPie.Location = new System.Drawing.Point(787, 183);
            this.chartPie.Name = "chartPie";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartPie.Series.Add(series2);
            this.chartPie.Size = new System.Drawing.Size(453, 486);
            this.chartPie.TabIndex = 15;
            this.chartPie.Text = "chartPie";
            this.chartPie.Click += new System.EventHandler(this.chartPie_Click);
            // 
            // panelTotal
            // 
            this.panelTotal.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelTotal.Controls.Add(this.lblTotalSummary);
            this.panelTotal.Controls.Add(this.lblTotalTitle);
            this.panelTotal.Location = new System.Drawing.Point(15, 503);
            this.panelTotal.Name = "panelTotal";
            this.panelTotal.Size = new System.Drawing.Size(739, 166);
            this.panelTotal.TabIndex = 16;
            // 
            // lblTotalSummary
            // 
            this.lblTotalSummary.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.lblTotalSummary.Location = new System.Drawing.Point(22, 37);
            this.lblTotalSummary.Name = "lblTotalSummary";
            this.lblTotalSummary.Size = new System.Drawing.Size(700, 120);
            this.lblTotalSummary.TabIndex = 1;
            this.lblTotalSummary.Text = "Tổng quan số liệu sẽ hiển thị ở đây.";
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.lblTotalTitle.Location = new System.Drawing.Point(18, 18);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(39, 19);
            this.lblTotalTitle.TabIndex = 0;
            this.lblTotalTitle.Text = "Total";
            // 
            // panelNotes
            // 
            this.panelNotes.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelNotes.Controls.Add(this.txtNotes);
            this.panelNotes.Controls.Add(this.lblNotes);
            this.panelNotes.Location = new System.Drawing.Point(827, 69);
            this.panelNotes.Name = "panelNotes";
            this.panelNotes.Size = new System.Drawing.Size(383, 75);
            this.panelNotes.TabIndex = 13;
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(22, 38);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(343, 20);
            this.txtNotes.TabIndex = 1;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.lblNotes.Location = new System.Drawing.Point(162, 6);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(55, 19);
            this.lblNotes.TabIndex = 0;
            this.lblNotes.Text = "Ghi chú";
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Location = new System.Drawing.Point(918, 13);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(66, 33);
            this.btnExportExcel.TabIndex = 17;
            this.btnExportExcel.Text = "Xuất Excel";
            this.btnExportExcel.UseVisualStyleBackColor = true;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(1006, 12);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(131, 33);
            this.button3.TabIndex = 18;
            this.button3.Text = "Xuất Excel (Tất cả NV)";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.btnExportAllExcel_Click);
            // 
            // btnExportAllExcel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1247, 685);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnExportExcel);
            this.Controls.Add(this.panelTotal);
            this.Controls.Add(this.chartPie);
            this.Controls.Add(this.chartBar);
            this.Controls.Add(this.panelNotes);
            this.Controls.Add(this.panelStatisticType);
            this.Controls.Add(this.panelEmployee);
            this.Controls.Add(this.btnApplyFilter);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "btnExportAllExcel";
            this.Text = "Statistics";
            this.panelEmployee.ResumeLayout(false);
            this.panelEmployee.PerformLayout();
            this.panelStatisticType.ResumeLayout(false);
            this.panelStatisticType.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPie)).EndInit();
            this.panelTotal.ResumeLayout(false);
            this.panelTotal.PerformLayout();
            this.panelNotes.ResumeLayout(false);
            this.panelNotes.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    

        // Các nút menu bên trái (chưa dùng)
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.Panel panelEmployee;
        private System.Windows.Forms.TextBox txtEmployeeId;
        private System.Windows.Forms.Label lblEmployeeTitle;
        private System.Windows.Forms.Panel panelStatisticType;
        private System.Windows.Forms.ComboBox cboStatisticType;
        private System.Windows.Forms.Label lblStatisticType;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBar;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPie;
        private System.Windows.Forms.Panel panelTotal;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Label lblTotalSummary;
        private System.Windows.Forms.Panel panelNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblNotes;

        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button button3;
    }
}
