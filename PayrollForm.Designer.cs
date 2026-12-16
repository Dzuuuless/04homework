namespace PayrollSystem.Forms
{
    partial class PayrollForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle40 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle41 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle42 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblStart = new System.Windows.Forms.Label();
            this.lblEnd = new System.Windows.Forms.Label();
            this.btnReportExcel = new Guna.UI2.WinForms.Guna2Button();
            this.btnReportWord = new Guna.UI2.WinForms.Guna2Button();
            this.btnReportPdf = new Guna.UI2.WinForms.Guna2Button();
            this.dtpPeriodStart = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.dtpPeriodEnd = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.dgvPayroll = new Guna.UI2.WinForms.Guna2DataGridView();
            this.btnCalculate = new Guna.UI2.WinForms.Guna2Button();
            this.btnRefresh = new Guna.UI2.WinForms.Guna2Button();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.btnImportPdf = new Guna.UI2.WinForms.Guna2Button();
            this.btnImportWord = new Guna.UI2.WinForms.Guna2Button();
            this.btnImportExcel = new Guna.UI2.WinForms.Guna2Button();
            this.btnSavePayrollChanges = new Guna.UI2.WinForms.Guna2Button();
            this.btnSearchEmployee = new Guna.UI2.WinForms.Guna2Button();
            this.txtSearchEmployee = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmbEmployeeRoleFilter = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnAdvanceExcel = new Guna.UI2.WinForms.Guna2Button();
            this.btnAdvancePdf = new Guna.UI2.WinForms.Guna2Button();
            this.btnSalaryWord = new Guna.UI2.WinForms.Guna2Button();
            this.btnSalaryExcel = new Guna.UI2.WinForms.Guna2Button();
            this.btnSalaryPdf = new Guna.UI2.WinForms.Guna2Button();
            this.btnAdvanceWord = new Guna.UI2.WinForms.Guna2Button();
            this.btnOpenEmployeePlan = new Guna.UI2.WinForms.Guna2Button();
            this.btnOpenAdvance = new Guna.UI2.WinForms.Guna2Button();
            this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.guna2GroupBox2 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.guna2GroupBox3 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayroll)).BeginInit();
            this.guna2GroupBox1.SuspendLayout();
            this.guna2GroupBox2.SuspendLayout();
            this.guna2GroupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblStart
            // 
            this.lblStart.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblStart.AutoSize = true;
            this.lblStart.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStart.Location = new System.Drawing.Point(38, 670);
            this.lblStart.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStart.Name = "lblStart";
            this.lblStart.Size = new System.Drawing.Size(239, 36);
            this.lblStart.TabIndex = 0;
            this.lblStart.Text = "Начало периода:";
            // 
            // lblEnd
            // 
            this.lblEnd.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblEnd.AutoSize = true;
            this.lblEnd.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblEnd.Location = new System.Drawing.Point(38, 797);
            this.lblEnd.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.Size = new System.Drawing.Size(224, 36);
            this.lblEnd.TabIndex = 2;
            this.lblEnd.Text = "Конец периода:";
            // 
            // btnReportExcel
            // 
            this.btnReportExcel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnReportExcel.Animated = true;
            this.btnReportExcel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnReportExcel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnReportExcel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnReportExcel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnReportExcel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnReportExcel.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnReportExcel.ForeColor = System.Drawing.Color.Black;
            this.btnReportExcel.Location = new System.Drawing.Point(3, 65);
            this.btnReportExcel.Name = "btnReportExcel";
            this.btnReportExcel.Size = new System.Drawing.Size(444, 103);
            this.btnReportExcel.TabIndex = 8;
            this.btnReportExcel.Text = "Общий Excel";
            // 
            // btnReportWord
            // 
            this.btnReportWord.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnReportWord.Animated = true;
            this.btnReportWord.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnReportWord.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnReportWord.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnReportWord.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnReportWord.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnReportWord.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnReportWord.ForeColor = System.Drawing.Color.Black;
            this.btnReportWord.Location = new System.Drawing.Point(3, 331);
            this.btnReportWord.Name = "btnReportWord";
            this.btnReportWord.Size = new System.Drawing.Size(444, 103);
            this.btnReportWord.TabIndex = 9;
            this.btnReportWord.Text = "Общий Word";
            // 
            // btnReportPdf
            // 
            this.btnReportPdf.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnReportPdf.Animated = true;
            this.btnReportPdf.BackColor = System.Drawing.Color.Transparent;
            this.btnReportPdf.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnReportPdf.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnReportPdf.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnReportPdf.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnReportPdf.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnReportPdf.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnReportPdf.ForeColor = System.Drawing.Color.Black;
            this.btnReportPdf.IndicateFocus = true;
            this.btnReportPdf.Location = new System.Drawing.Point(0, 200);
            this.btnReportPdf.Name = "btnReportPdf";
            this.btnReportPdf.Size = new System.Drawing.Size(447, 103);
            this.btnReportPdf.TabIndex = 10;
            this.btnReportPdf.Text = "Общий Pdf";
            // 
            // dtpPeriodStart
            // 
            this.dtpPeriodStart.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dtpPeriodStart.Checked = true;
            this.dtpPeriodStart.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.dtpPeriodStart.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dtpPeriodStart.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpPeriodStart.Location = new System.Drawing.Point(398, 673);
            this.dtpPeriodStart.MaxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);
            this.dtpPeriodStart.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            this.dtpPeriodStart.Name = "dtpPeriodStart";
            this.dtpPeriodStart.Size = new System.Drawing.Size(454, 35);
            this.dtpPeriodStart.TabIndex = 11;
            this.dtpPeriodStart.Value = new System.DateTime(2026, 12, 9, 16, 28, 27, 621);
            // 
            // dtpPeriodEnd
            // 
            this.dtpPeriodEnd.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dtpPeriodEnd.Checked = true;
            this.dtpPeriodEnd.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.dtpPeriodEnd.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dtpPeriodEnd.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpPeriodEnd.Location = new System.Drawing.Point(398, 797);
            this.dtpPeriodEnd.MaxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);
            this.dtpPeriodEnd.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            this.dtpPeriodEnd.Name = "dtpPeriodEnd";
            this.dtpPeriodEnd.Size = new System.Drawing.Size(454, 35);
            this.dtpPeriodEnd.TabIndex = 12;
            this.dtpPeriodEnd.Value = new System.DateTime(2026, 12, 9, 16, 28, 27, 621);
            // 
            // dgvPayroll
            // 
            dataGridViewCellStyle40.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(216)))), ((int)(((byte)(189)))));
            this.dgvPayroll.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle40;
            this.dgvPayroll.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dataGridViewCellStyle41.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle41.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            dataGridViewCellStyle41.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle41.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle41.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle41.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle41.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPayroll.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle41;
            this.dgvPayroll.ColumnHeadersHeight = 18;
            this.dgvPayroll.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle42.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle42.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(229)))), ((int)(((byte)(211)))));
            dataGridViewCellStyle42.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle42.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle42.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(169)))), ((int)(((byte)(107)))));
            dataGridViewCellStyle42.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle42.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPayroll.DefaultCellStyle = dataGridViewCellStyle42;
            this.dgvPayroll.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvPayroll.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(209)))), ((int)(((byte)(177)))));
            this.dgvPayroll.Location = new System.Drawing.Point(0, 0);
            this.dgvPayroll.Name = "dgvPayroll";
            this.dgvPayroll.RowHeadersVisible = false;
            this.dgvPayroll.RowHeadersWidth = 62;
            this.dgvPayroll.RowTemplate.Height = 28;
            this.dgvPayroll.Size = new System.Drawing.Size(2736, 440);
            this.dgvPayroll.TabIndex = 13;
            this.dgvPayroll.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Carrot;
            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(216)))), ((int)(((byte)(189)))));
            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvPayroll.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvPayroll.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvPayroll.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(209)))), ((int)(((byte)(177)))));
            this.dgvPayroll.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.dgvPayroll.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvPayroll.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dgvPayroll.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvPayroll.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvPayroll.ThemeStyle.HeaderStyle.Height = 18;
            this.dgvPayroll.ThemeStyle.ReadOnly = false;
            this.dgvPayroll.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(229)))), ((int)(((byte)(211)))));
            this.dgvPayroll.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPayroll.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dgvPayroll.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvPayroll.ThemeStyle.RowsStyle.Height = 28;
            this.dgvPayroll.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(169)))), ((int)(((byte)(107)))));
            this.dgvPayroll.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnCalculate.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCalculate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCalculate.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCalculate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCalculate.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnCalculate.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCalculate.ForeColor = System.Drawing.Color.Black;
            this.btnCalculate.Location = new System.Drawing.Point(20, 893);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(332, 103);
            this.btnCalculate.TabIndex = 14;
            this.btnCalculate.Text = "Рассчитать";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRefresh.Animated = true;
            this.btnRefresh.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRefresh.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRefresh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRefresh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRefresh.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnRefresh.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnRefresh.ForeColor = System.Drawing.Color.Black;
            this.btnRefresh.Location = new System.Drawing.Point(398, 893);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(296, 103);
            this.btnRefresh.TabIndex = 15;
            this.btnRefresh.Text = "Обновить";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnClose.Animated = true;
            this.btnClose.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClose.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClose.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClose.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnClose.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnClose.ForeColor = System.Drawing.Color.Black;
            this.btnClose.Location = new System.Drawing.Point(734, 893);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(309, 103);
            this.btnClose.TabIndex = 16;
            this.btnClose.Text = "Закрыть";
            // 
            // btnImportPdf
            // 
            this.btnImportPdf.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnImportPdf.Animated = true;
            this.btnImportPdf.BackColor = System.Drawing.Color.Transparent;
            this.btnImportPdf.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnImportPdf.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnImportPdf.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnImportPdf.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnImportPdf.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnImportPdf.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnImportPdf.ForeColor = System.Drawing.Color.Black;
            this.btnImportPdf.IndicateFocus = true;
            this.btnImportPdf.Location = new System.Drawing.Point(1923, 1098);
            this.btnImportPdf.Name = "btnImportPdf";
            this.btnImportPdf.Size = new System.Drawing.Size(309, 103);
            this.btnImportPdf.TabIndex = 19;
            this.btnImportPdf.Text = "Импорт Pdf";
            // 
            // btnImportWord
            // 
            this.btnImportWord.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnImportWord.Animated = true;
            this.btnImportWord.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnImportWord.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnImportWord.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnImportWord.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnImportWord.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnImportWord.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnImportWord.ForeColor = System.Drawing.Color.Black;
            this.btnImportWord.Location = new System.Drawing.Point(2276, 1098);
            this.btnImportWord.Name = "btnImportWord";
            this.btnImportWord.Size = new System.Drawing.Size(309, 103);
            this.btnImportWord.TabIndex = 18;
            this.btnImportWord.Text = "Импорт Word";
            // 
            // btnImportExcel
            // 
            this.btnImportExcel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnImportExcel.Animated = true;
            this.btnImportExcel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnImportExcel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnImportExcel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnImportExcel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnImportExcel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnImportExcel.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnImportExcel.ForeColor = System.Drawing.Color.Black;
            this.btnImportExcel.Location = new System.Drawing.Point(1565, 1098);
            this.btnImportExcel.Name = "btnImportExcel";
            this.btnImportExcel.Size = new System.Drawing.Size(309, 103);
            this.btnImportExcel.TabIndex = 17;
            this.btnImportExcel.Text = "Импорт Excel";
            // 
            // btnSavePayrollChanges
            // 
            this.btnSavePayrollChanges.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSavePayrollChanges.Animated = true;
            this.btnSavePayrollChanges.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSavePayrollChanges.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSavePayrollChanges.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSavePayrollChanges.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSavePayrollChanges.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnSavePayrollChanges.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSavePayrollChanges.ForeColor = System.Drawing.Color.Black;
            this.btnSavePayrollChanges.Location = new System.Drawing.Point(20, 1045);
            this.btnSavePayrollChanges.Name = "btnSavePayrollChanges";
            this.btnSavePayrollChanges.Size = new System.Drawing.Size(332, 103);
            this.btnSavePayrollChanges.TabIndex = 21;
            this.btnSavePayrollChanges.Text = "Сохранить";
            // 
            // btnSearchEmployee
            // 
            this.btnSearchEmployee.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSearchEmployee.Animated = true;
            this.btnSearchEmployee.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSearchEmployee.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSearchEmployee.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSearchEmployee.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSearchEmployee.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnSearchEmployee.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSearchEmployee.ForeColor = System.Drawing.Color.Black;
            this.btnSearchEmployee.Location = new System.Drawing.Point(458, 487);
            this.btnSearchEmployee.Name = "btnSearchEmployee";
            this.btnSearchEmployee.Size = new System.Drawing.Size(226, 49);
            this.btnSearchEmployee.TabIndex = 24;
            this.btnSearchEmployee.Text = "Поиск";
            // 
            // txtSearchEmployee
            // 
            this.txtSearchEmployee.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtSearchEmployee.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtSearchEmployee.BorderColor = System.Drawing.Color.Black;
            this.txtSearchEmployee.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchEmployee.DefaultText = "";
            this.txtSearchEmployee.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearchEmployee.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearchEmployee.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchEmployee.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchEmployee.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchEmployee.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtSearchEmployee.ForeColor = System.Drawing.Color.Black;
            this.txtSearchEmployee.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchEmployee.Location = new System.Drawing.Point(43, 487);
            this.txtSearchEmployee.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.txtSearchEmployee.Name = "txtSearchEmployee";
            this.txtSearchEmployee.PasswordChar = '\0';
            this.txtSearchEmployee.PlaceholderText = "";
            this.txtSearchEmployee.SelectedText = "";
            this.txtSearchEmployee.Size = new System.Drawing.Size(404, 49);
            this.txtSearchEmployee.TabIndex = 28;
            // 
            // cmbEmployeeRoleFilter
            // 
            this.cmbEmployeeRoleFilter.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmbEmployeeRoleFilter.BackColor = System.Drawing.Color.Transparent;
            this.cmbEmployeeRoleFilter.BorderColor = System.Drawing.Color.Black;
            this.cmbEmployeeRoleFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbEmployeeRoleFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmployeeRoleFilter.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbEmployeeRoleFilter.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbEmployeeRoleFilter.Font = new System.Drawing.Font("Times New Roman", 14F);
            this.cmbEmployeeRoleFilter.ForeColor = System.Drawing.Color.Black;
            this.cmbEmployeeRoleFilter.ItemHeight = 30;
            this.cmbEmployeeRoleFilter.Location = new System.Drawing.Point(856, 487);
            this.cmbEmployeeRoleFilter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbEmployeeRoleFilter.Name = "cmbEmployeeRoleFilter";
            this.cmbEmployeeRoleFilter.Size = new System.Drawing.Size(380, 36);
            this.cmbEmployeeRoleFilter.TabIndex = 29;
            // 
            // btnAdvanceExcel
            // 
            this.btnAdvanceExcel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAdvanceExcel.Animated = true;
            this.btnAdvanceExcel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAdvanceExcel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAdvanceExcel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAdvanceExcel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAdvanceExcel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnAdvanceExcel.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAdvanceExcel.ForeColor = System.Drawing.Color.Black;
            this.btnAdvanceExcel.Location = new System.Drawing.Point(3, 65);
            this.btnAdvanceExcel.Name = "btnAdvanceExcel";
            this.btnAdvanceExcel.Size = new System.Drawing.Size(448, 103);
            this.btnAdvanceExcel.TabIndex = 30;
            this.btnAdvanceExcel.Text = "Авансы Excel";
            // 
            // btnAdvancePdf
            // 
            this.btnAdvancePdf.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAdvancePdf.Animated = true;
            this.btnAdvancePdf.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAdvancePdf.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAdvancePdf.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAdvancePdf.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAdvancePdf.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnAdvancePdf.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAdvancePdf.ForeColor = System.Drawing.Color.Black;
            this.btnAdvancePdf.Location = new System.Drawing.Point(3, 200);
            this.btnAdvancePdf.Name = "btnAdvancePdf";
            this.btnAdvancePdf.Size = new System.Drawing.Size(448, 103);
            this.btnAdvancePdf.TabIndex = 31;
            this.btnAdvancePdf.Text = "Авансы Pdf";
            // 
            // btnSalaryWord
            // 
            this.btnSalaryWord.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSalaryWord.Animated = true;
            this.btnSalaryWord.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSalaryWord.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSalaryWord.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSalaryWord.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSalaryWord.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnSalaryWord.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSalaryWord.ForeColor = System.Drawing.Color.Black;
            this.btnSalaryWord.Location = new System.Drawing.Point(3, 331);
            this.btnSalaryWord.Name = "btnSalaryWord";
            this.btnSalaryWord.Size = new System.Drawing.Size(444, 103);
            this.btnSalaryWord.TabIndex = 32;
            this.btnSalaryWord.Text = "Зарплата Word";
            // 
            // btnSalaryExcel
            // 
            this.btnSalaryExcel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSalaryExcel.Animated = true;
            this.btnSalaryExcel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSalaryExcel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSalaryExcel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSalaryExcel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSalaryExcel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnSalaryExcel.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSalaryExcel.ForeColor = System.Drawing.Color.Black;
            this.btnSalaryExcel.Location = new System.Drawing.Point(3, 65);
            this.btnSalaryExcel.Name = "btnSalaryExcel";
            this.btnSalaryExcel.Size = new System.Drawing.Size(444, 103);
            this.btnSalaryExcel.TabIndex = 33;
            this.btnSalaryExcel.Text = "Зарплата Excel";
            // 
            // btnSalaryPdf
            // 
            this.btnSalaryPdf.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSalaryPdf.Animated = true;
            this.btnSalaryPdf.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSalaryPdf.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSalaryPdf.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSalaryPdf.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSalaryPdf.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnSalaryPdf.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSalaryPdf.ForeColor = System.Drawing.Color.Black;
            this.btnSalaryPdf.Location = new System.Drawing.Point(3, 200);
            this.btnSalaryPdf.Name = "btnSalaryPdf";
            this.btnSalaryPdf.Size = new System.Drawing.Size(444, 103);
            this.btnSalaryPdf.TabIndex = 34;
            this.btnSalaryPdf.Text = "Зарплата Pdf";
            // 
            // btnAdvanceWord
            // 
            this.btnAdvanceWord.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAdvanceWord.Animated = true;
            this.btnAdvanceWord.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAdvanceWord.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAdvanceWord.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAdvanceWord.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAdvanceWord.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnAdvanceWord.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAdvanceWord.ForeColor = System.Drawing.Color.Black;
            this.btnAdvanceWord.Location = new System.Drawing.Point(3, 331);
            this.btnAdvanceWord.Name = "btnAdvanceWord";
            this.btnAdvanceWord.Size = new System.Drawing.Size(444, 103);
            this.btnAdvanceWord.TabIndex = 35;
            this.btnAdvanceWord.Text = "Авансы Word";
            // 
            // btnOpenEmployeePlan
            // 
            this.btnOpenEmployeePlan.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnOpenEmployeePlan.Animated = true;
            this.btnOpenEmployeePlan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnOpenEmployeePlan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnOpenEmployeePlan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnOpenEmployeePlan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnOpenEmployeePlan.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnOpenEmployeePlan.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnOpenEmployeePlan.ForeColor = System.Drawing.Color.Black;
            this.btnOpenEmployeePlan.Location = new System.Drawing.Point(398, 1045);
            this.btnOpenEmployeePlan.Name = "btnOpenEmployeePlan";
            this.btnOpenEmployeePlan.Size = new System.Drawing.Size(309, 103);
            this.btnOpenEmployeePlan.TabIndex = 39;
            this.btnOpenEmployeePlan.Text = "План";
            this.btnOpenEmployeePlan.Click += new System.EventHandler(this.btnOpenEmployeePlan_Click);
            // 
            // btnOpenAdvance
            // 
            this.btnOpenAdvance.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnOpenAdvance.Animated = true;
            this.btnOpenAdvance.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnOpenAdvance.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnOpenAdvance.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnOpenAdvance.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnOpenAdvance.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnOpenAdvance.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnOpenAdvance.ForeColor = System.Drawing.Color.Black;
            this.btnOpenAdvance.Location = new System.Drawing.Point(734, 1045);
            this.btnOpenAdvance.Name = "btnOpenAdvance";
            this.btnOpenAdvance.Size = new System.Drawing.Size(309, 103);
            this.btnOpenAdvance.TabIndex = 40;
            this.btnOpenAdvance.Text = "Аванс";
            this.btnOpenAdvance.Click += new System.EventHandler(this.btnOpenAdvance_Click);
            // 
            // guna2GroupBox1
            // 
            this.guna2GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.guna2GroupBox1.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            this.guna2GroupBox1.Controls.Add(this.btnAdvanceExcel);
            this.guna2GroupBox1.Controls.Add(this.btnAdvancePdf);
            this.guna2GroupBox1.Controls.Add(this.btnAdvanceWord);
            this.guna2GroupBox1.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.guna2GroupBox1.ForeColor = System.Drawing.Color.Black;
            this.guna2GroupBox1.Location = new System.Drawing.Point(1399, 549);
            this.guna2GroupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.guna2GroupBox1.Name = "guna2GroupBox1";
            this.guna2GroupBox1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.guna2GroupBox1.Size = new System.Drawing.Size(450, 437);
            this.guna2GroupBox1.TabIndex = 41;
            this.guna2GroupBox1.Text = "Авансы";
            // 
            // guna2GroupBox2
            // 
            this.guna2GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.guna2GroupBox2.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            this.guna2GroupBox2.Controls.Add(this.btnSalaryExcel);
            this.guna2GroupBox2.Controls.Add(this.btnSalaryPdf);
            this.guna2GroupBox2.Controls.Add(this.btnSalaryWord);
            this.guna2GroupBox2.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.guna2GroupBox2.ForeColor = System.Drawing.Color.Black;
            this.guna2GroupBox2.Location = new System.Drawing.Point(1877, 549);
            this.guna2GroupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.guna2GroupBox2.Name = "guna2GroupBox2";
            this.guna2GroupBox2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.guna2GroupBox2.Size = new System.Drawing.Size(450, 437);
            this.guna2GroupBox2.TabIndex = 42;
            this.guna2GroupBox2.Text = "Зарплата";
            // 
            // guna2GroupBox3
            // 
            this.guna2GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.guna2GroupBox3.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            this.guna2GroupBox3.Controls.Add(this.btnReportWord);
            this.guna2GroupBox3.Controls.Add(this.btnReportPdf);
            this.guna2GroupBox3.Controls.Add(this.btnReportExcel);
            this.guna2GroupBox3.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.guna2GroupBox3.ForeColor = System.Drawing.Color.Black;
            this.guna2GroupBox3.Location = new System.Drawing.Point(2351, 549);
            this.guna2GroupBox3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.guna2GroupBox3.Name = "guna2GroupBox3";
            this.guna2GroupBox3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.guna2GroupBox3.Size = new System.Drawing.Size(450, 437);
            this.guna2GroupBox3.TabIndex = 42;
            this.guna2GroupBox3.Text = "Общий";
            // 
            // guna2HtmlLabel4
            // 
            this.guna2HtmlLabel4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.guna2HtmlLabel4.AutoSize = false;
            this.guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel4.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.guna2HtmlLabel4.Location = new System.Drawing.Point(2005, 472);
            this.guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            this.guna2HtmlLabel4.Size = new System.Drawing.Size(172, 58);
            this.guna2HtmlLabel4.TabIndex = 43;
            this.guna2HtmlLabel4.Text = "Отчеты:";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(710, 487);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 36);
            this.label1.TabIndex = 44;
            this.label1.Text = "Фильтр:";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(1968, 1011);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(194, 55);
            this.label2.TabIndex = 45;
            this.label2.Text = "Импорт:";
            // 
            // PayrollForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2736, 1290);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.guna2HtmlLabel4);
            this.Controls.Add(this.guna2GroupBox3);
            this.Controls.Add(this.guna2GroupBox2);
            this.Controls.Add(this.guna2GroupBox1);
            this.Controls.Add(this.btnOpenAdvance);
            this.Controls.Add(this.btnOpenEmployeePlan);
            this.Controls.Add(this.cmbEmployeeRoleFilter);
            this.Controls.Add(this.txtSearchEmployee);
            this.Controls.Add(this.btnSearchEmployee);
            this.Controls.Add(this.btnSavePayrollChanges);
            this.Controls.Add(this.btnImportPdf);
            this.Controls.Add(this.btnImportWord);
            this.Controls.Add(this.btnImportExcel);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.dgvPayroll);
            this.Controls.Add(this.dtpPeriodEnd);
            this.Controls.Add(this.dtpPeriodStart);
            this.Controls.Add(this.lblEnd);
            this.Controls.Add(this.lblStart);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "PayrollForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Расчет зарплаты";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayroll)).EndInit();
            this.guna2GroupBox1.ResumeLayout(false);
            this.guna2GroupBox2.ResumeLayout(false);
            this.guna2GroupBox3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.Label lblEnd;
        private Guna.UI2.WinForms.Guna2Button btnReportExcel;
        private Guna.UI2.WinForms.Guna2Button btnReportWord;
        private Guna.UI2.WinForms.Guna2Button btnReportPdf;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpPeriodStart;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpPeriodEnd;
        private Guna.UI2.WinForms.Guna2DataGridView dgvPayroll;
        private Guna.UI2.WinForms.Guna2Button btnCalculate;
        private Guna.UI2.WinForms.Guna2Button btnRefresh;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private Guna.UI2.WinForms.Guna2Button btnImportPdf;
        private Guna.UI2.WinForms.Guna2Button btnImportWord;
        private Guna.UI2.WinForms.Guna2Button btnImportExcel;
        private Guna.UI2.WinForms.Guna2Button btnSavePayrollChanges;
        private Guna.UI2.WinForms.Guna2Button btnSearchEmployee;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchEmployee;
        private Guna.UI2.WinForms.Guna2ComboBox cmbEmployeeRoleFilter;
        private Guna.UI2.WinForms.Guna2Button btnAdvanceExcel;
        private Guna.UI2.WinForms.Guna2Button btnAdvancePdf;
        private Guna.UI2.WinForms.Guna2Button btnSalaryWord;
        private Guna.UI2.WinForms.Guna2Button btnSalaryExcel;
        private Guna.UI2.WinForms.Guna2Button btnSalaryPdf;
        private Guna.UI2.WinForms.Guna2Button btnAdvanceWord;
        private Guna.UI2.WinForms.Guna2Button btnOpenEmployeePlan;
        private Guna.UI2.WinForms.Guna2Button btnOpenAdvance;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox2;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox3;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}