namespace PayrollSystem.Forms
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
            this.components = new System.ComponentModel.Container();
            this.guna2ColorTransition1 = new Guna.UI2.WinForms.Guna2ColorTransition(this.components);
            this.btnAdvance = new Guna.UI2.WinForms.Guna2Button();
            this.btnEmployeePlan = new Guna.UI2.WinForms.Guna2Button();
            this.btnApproval = new Guna.UI2.WinForms.Guna2Button();
            this.btnPayroll = new Guna.UI2.WinForms.Guna2Button();
            this.btnWorkRecords = new Guna.UI2.WinForms.Guna2Button();
            this.btnTimesheet = new Guna.UI2.WinForms.Guna2Button();
            this.btnEmployees = new Guna.UI2.WinForms.Guna2Button();
            this.btnExit = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();
            // 
            // guna2ColorTransition1
            // 
            this.guna2ColorTransition1.ColorArray = new System.Drawing.Color[] {
        System.Drawing.Color.Red,
        System.Drawing.Color.Blue,
        System.Drawing.Color.Orange};
            // 
            // btnAdvance
            // 
            this.btnAdvance.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAdvance.Animated = true;
            this.btnAdvance.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAdvance.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAdvance.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAdvance.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAdvance.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnAdvance.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAdvance.ForeColor = System.Drawing.Color.Black;
            this.btnAdvance.Location = new System.Drawing.Point(445, 624);
            this.btnAdvance.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdvance.Name = "btnAdvance";
            this.btnAdvance.Size = new System.Drawing.Size(305, 76);
            this.btnAdvance.TabIndex = 11;
            this.btnAdvance.Text = "Аванс";
            this.btnAdvance.Click += new System.EventHandler(this.btnAdvance_Click);
            // 
            // btnEmployeePlan
            // 
            this.btnEmployeePlan.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnEmployeePlan.Animated = true;
            this.btnEmployeePlan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnEmployeePlan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnEmployeePlan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEmployeePlan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnEmployeePlan.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnEmployeePlan.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnEmployeePlan.ForeColor = System.Drawing.Color.Black;
            this.btnEmployeePlan.Location = new System.Drawing.Point(445, 527);
            this.btnEmployeePlan.Margin = new System.Windows.Forms.Padding(2);
            this.btnEmployeePlan.Name = "btnEmployeePlan";
            this.btnEmployeePlan.Size = new System.Drawing.Size(305, 76);
            this.btnEmployeePlan.TabIndex = 12;
            this.btnEmployeePlan.Text = "План";
            this.btnEmployeePlan.Click += new System.EventHandler(this.btnEmployeePlan_Click);
            // 
            // btnApproval
            // 
            this.btnApproval.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnApproval.Animated = true;
            this.btnApproval.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnApproval.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnApproval.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnApproval.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnApproval.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnApproval.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnApproval.ForeColor = System.Drawing.Color.Black;
            this.btnApproval.Location = new System.Drawing.Point(445, 430);
            this.btnApproval.Margin = new System.Windows.Forms.Padding(2);
            this.btnApproval.Name = "btnApproval";
            this.btnApproval.Size = new System.Drawing.Size(305, 76);
            this.btnApproval.TabIndex = 13;
            this.btnApproval.Text = "Утверждение зарплаты";
            // 
            // btnPayroll
            // 
            this.btnPayroll.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPayroll.Animated = true;
            this.btnPayroll.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPayroll.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPayroll.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPayroll.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPayroll.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnPayroll.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnPayroll.ForeColor = System.Drawing.Color.Black;
            this.btnPayroll.Location = new System.Drawing.Point(445, 326);
            this.btnPayroll.Margin = new System.Windows.Forms.Padding(2);
            this.btnPayroll.Name = "btnPayroll";
            this.btnPayroll.Size = new System.Drawing.Size(305, 76);
            this.btnPayroll.TabIndex = 14;
            this.btnPayroll.Text = "Расчет зарплаты";
            // 
            // btnWorkRecords
            // 
            this.btnWorkRecords.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnWorkRecords.Animated = true;
            this.btnWorkRecords.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnWorkRecords.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnWorkRecords.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnWorkRecords.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnWorkRecords.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnWorkRecords.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnWorkRecords.ForeColor = System.Drawing.Color.Black;
            this.btnWorkRecords.Location = new System.Drawing.Point(445, 223);
            this.btnWorkRecords.Margin = new System.Windows.Forms.Padding(2);
            this.btnWorkRecords.Name = "btnWorkRecords";
            this.btnWorkRecords.Size = new System.Drawing.Size(305, 76);
            this.btnWorkRecords.TabIndex = 15;
            this.btnWorkRecords.Text = "Выполненные работы";
            // 
            // btnTimesheet
            // 
            this.btnTimesheet.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnTimesheet.Animated = true;
            this.btnTimesheet.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTimesheet.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTimesheet.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTimesheet.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTimesheet.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnTimesheet.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnTimesheet.ForeColor = System.Drawing.Color.Black;
            this.btnTimesheet.Location = new System.Drawing.Point(445, 121);
            this.btnTimesheet.Margin = new System.Windows.Forms.Padding(2);
            this.btnTimesheet.Name = "btnTimesheet";
            this.btnTimesheet.Size = new System.Drawing.Size(305, 76);
            this.btnTimesheet.TabIndex = 16;
            this.btnTimesheet.Text = "Табель рабочего времени";
            // 
            // btnEmployees
            // 
            this.btnEmployees.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnEmployees.Animated = true;
            this.btnEmployees.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnEmployees.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnEmployees.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEmployees.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnEmployees.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnEmployees.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnEmployees.ForeColor = System.Drawing.Color.Black;
            this.btnEmployees.Location = new System.Drawing.Point(445, 11);
            this.btnEmployees.Margin = new System.Windows.Forms.Padding(2);
            this.btnEmployees.Name = "btnEmployees";
            this.btnEmployees.Size = new System.Drawing.Size(305, 76);
            this.btnEmployees.TabIndex = 17;
            this.btnEmployees.Text = "Сотрудники";
            // 
            // btnExit
            // 
            this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnExit.Animated = true;
            this.btnExit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnExit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnExit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnExit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnExit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnExit.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnExit.ForeColor = System.Drawing.Color.Black;
            this.btnExit.Location = new System.Drawing.Point(445, 732);
            this.btnExit.Margin = new System.Windows.Forms.Padding(2);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(305, 76);
            this.btnExit.TabIndex = 18;
            this.btnExit.Text = "Выход";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1295, 807);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnEmployees);
            this.Controls.Add(this.btnTimesheet);
            this.Controls.Add(this.btnWorkRecords);
            this.Controls.Add(this.btnPayroll);
            this.Controls.Add(this.btnApproval);
            this.Controls.Add(this.btnEmployeePlan);
            this.Controls.Add(this.btnAdvance);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Главное меню";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2ColorTransition guna2ColorTransition1;
        private Guna.UI2.WinForms.Guna2Button btnAdvance;
        private Guna.UI2.WinForms.Guna2Button btnEmployeePlan;
        private Guna.UI2.WinForms.Guna2Button btnApproval;
        private Guna.UI2.WinForms.Guna2Button btnPayroll;
        private Guna.UI2.WinForms.Guna2Button btnWorkRecords;
        private Guna.UI2.WinForms.Guna2Button btnTimesheet;
        private Guna.UI2.WinForms.Guna2Button btnEmployees;
        private Guna.UI2.WinForms.Guna2Button btnExit;
    }
}