namespace PayrollSystem.Forms
{
    partial class EmployeePlanForm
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
            this.labelEmployee = new System.Windows.Forms.Label();
            this.labelMonth = new System.Windows.Forms.Label();
            this.labelHours = new System.Windows.Forms.Label();
            this.labelQuantity = new System.Windows.Forms.Label();
            this.labelAmount = new System.Windows.Forms.Label();
            this.labelPremium = new System.Windows.Forms.Label();
            this.dtpMonth = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            this.cmbEmployee = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtPlannedHours = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPlannedQuantity = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPlannedAmount = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtBonusPercent = new Guna.UI2.WinForms.Guna2TextBox();
            this.SuspendLayout();
            // 
            // labelEmployee
            // 
            this.labelEmployee.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelEmployee.AutoSize = true;
            this.labelEmployee.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelEmployee.Location = new System.Drawing.Point(222, 66);
            this.labelEmployee.Name = "labelEmployee";
            this.labelEmployee.Size = new System.Drawing.Size(112, 24);
            this.labelEmployee.TabIndex = 0;
            this.labelEmployee.Text = "Сотрудник:";
            // 
            // labelMonth
            // 
            this.labelMonth.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelMonth.AutoSize = true;
            this.labelMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelMonth.Location = new System.Drawing.Point(222, 115);
            this.labelMonth.Name = "labelMonth";
            this.labelMonth.Size = new System.Drawing.Size(130, 24);
            this.labelMonth.TabIndex = 2;
            this.labelMonth.Text = "Месяц плана:";
            // 
            // labelHours
            // 
            this.labelHours.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelHours.AutoSize = true;
            this.labelHours.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelHours.Location = new System.Drawing.Point(222, 159);
            this.labelHours.Name = "labelHours";
            this.labelHours.Size = new System.Drawing.Size(116, 24);
            this.labelHours.TabIndex = 4;
            this.labelHours.Text = "План часов:";
            // 
            // labelQuantity
            // 
            this.labelQuantity.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelQuantity.AutoSize = true;
            this.labelQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelQuantity.Location = new System.Drawing.Point(222, 204);
            this.labelQuantity.Name = "labelQuantity";
            this.labelQuantity.Size = new System.Drawing.Size(167, 24);
            this.labelQuantity.TabIndex = 6;
            this.labelQuantity.Text = "План количества:";
            // 
            // labelAmount
            // 
            this.labelAmount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelAmount.AutoSize = true;
            this.labelAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelAmount.Location = new System.Drawing.Point(222, 250);
            this.labelAmount.Name = "labelAmount";
            this.labelAmount.Size = new System.Drawing.Size(180, 24);
            this.labelAmount.TabIndex = 8;
            this.labelAmount.Text = "План суммы работ:";
            // 
            // labelPremium
            // 
            this.labelPremium.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelPremium.AutoSize = true;
            this.labelPremium.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPremium.Location = new System.Drawing.Point(222, 288);
            this.labelPremium.Name = "labelPremium";
            this.labelPremium.Size = new System.Drawing.Size(109, 24);
            this.labelPremium.TabIndex = 10;
            this.labelPremium.Text = "Премия, %:";
            // 
            // dtpMonth
            // 
            this.dtpMonth.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dtpMonth.Checked = true;
            this.dtpMonth.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.dtpMonth.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dtpMonth.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpMonth.Location = new System.Drawing.Point(422, 112);
            this.dtpMonth.Margin = new System.Windows.Forms.Padding(2);
            this.dtpMonth.MaxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);
            this.dtpMonth.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            this.dtpMonth.Name = "dtpMonth";
            this.dtpMonth.Size = new System.Drawing.Size(317, 23);
            this.dtpMonth.TabIndex = 14;
            this.dtpMonth.Value = new System.DateTime(2026, 12, 9, 17, 11, 5, 451);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSave.Animated = true;
            this.btnSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(226, 360);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(144, 55);
            this.btnSave.TabIndex = 20;
            this.btnSave.Text = "Сохранить";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnCancel.Animated = true;
            this.btnCancel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.Location = new System.Drawing.Point(595, 360);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(144, 55);
            this.btnCancel.TabIndex = 21;
            this.btnCancel.Text = "Закрыть";
            // 
            // cmbEmployee
            // 
            this.cmbEmployee.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmbEmployee.BackColor = System.Drawing.Color.Transparent;
            this.cmbEmployee.BorderColor = System.Drawing.Color.Black;
            this.cmbEmployee.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmployee.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbEmployee.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbEmployee.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.cmbEmployee.ForeColor = System.Drawing.Color.Black;
            this.cmbEmployee.ItemHeight = 30;
            this.cmbEmployee.Location = new System.Drawing.Point(422, 64);
            this.cmbEmployee.Margin = new System.Windows.Forms.Padding(2);
            this.cmbEmployee.Name = "cmbEmployee";
            this.cmbEmployee.Size = new System.Drawing.Size(318, 36);
            this.cmbEmployee.TabIndex = 22;
            // 
            // txtPlannedHours
            // 
            this.txtPlannedHours.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPlannedHours.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtPlannedHours.BorderColor = System.Drawing.Color.Black;
            this.txtPlannedHours.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPlannedHours.DefaultText = "";
            this.txtPlannedHours.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPlannedHours.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPlannedHours.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPlannedHours.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPlannedHours.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPlannedHours.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtPlannedHours.ForeColor = System.Drawing.Color.Black;
            this.txtPlannedHours.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPlannedHours.Location = new System.Drawing.Point(422, 159);
            this.txtPlannedHours.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPlannedHours.Name = "txtPlannedHours";
            this.txtPlannedHours.PasswordChar = '\0';
            this.txtPlannedHours.PlaceholderText = "";
            this.txtPlannedHours.SelectedText = "";
            this.txtPlannedHours.Size = new System.Drawing.Size(311, 21);
            this.txtPlannedHours.TabIndex = 34;
            // 
            // txtPlannedQuantity
            // 
            this.txtPlannedQuantity.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPlannedQuantity.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtPlannedQuantity.BorderColor = System.Drawing.Color.Black;
            this.txtPlannedQuantity.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPlannedQuantity.DefaultText = "";
            this.txtPlannedQuantity.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPlannedQuantity.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPlannedQuantity.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPlannedQuantity.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPlannedQuantity.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPlannedQuantity.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtPlannedQuantity.ForeColor = System.Drawing.Color.Black;
            this.txtPlannedQuantity.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPlannedQuantity.Location = new System.Drawing.Point(422, 204);
            this.txtPlannedQuantity.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPlannedQuantity.Name = "txtPlannedQuantity";
            this.txtPlannedQuantity.PasswordChar = '\0';
            this.txtPlannedQuantity.PlaceholderText = "";
            this.txtPlannedQuantity.SelectedText = "";
            this.txtPlannedQuantity.Size = new System.Drawing.Size(311, 21);
            this.txtPlannedQuantity.TabIndex = 35;
            // 
            // txtPlannedAmount
            // 
            this.txtPlannedAmount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPlannedAmount.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtPlannedAmount.BorderColor = System.Drawing.Color.Black;
            this.txtPlannedAmount.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPlannedAmount.DefaultText = "";
            this.txtPlannedAmount.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPlannedAmount.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPlannedAmount.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPlannedAmount.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPlannedAmount.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPlannedAmount.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtPlannedAmount.ForeColor = System.Drawing.Color.Black;
            this.txtPlannedAmount.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPlannedAmount.Location = new System.Drawing.Point(422, 250);
            this.txtPlannedAmount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPlannedAmount.Name = "txtPlannedAmount";
            this.txtPlannedAmount.PasswordChar = '\0';
            this.txtPlannedAmount.PlaceholderText = "";
            this.txtPlannedAmount.SelectedText = "";
            this.txtPlannedAmount.Size = new System.Drawing.Size(311, 21);
            this.txtPlannedAmount.TabIndex = 36;
            // 
            // txtBonusPercent
            // 
            this.txtBonusPercent.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtBonusPercent.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtBonusPercent.BorderColor = System.Drawing.Color.Black;
            this.txtBonusPercent.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBonusPercent.DefaultText = "";
            this.txtBonusPercent.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtBonusPercent.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtBonusPercent.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBonusPercent.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBonusPercent.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtBonusPercent.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtBonusPercent.ForeColor = System.Drawing.Color.Black;
            this.txtBonusPercent.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtBonusPercent.Location = new System.Drawing.Point(422, 288);
            this.txtBonusPercent.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtBonusPercent.Name = "txtBonusPercent";
            this.txtBonusPercent.PasswordChar = '\0';
            this.txtBonusPercent.PlaceholderText = "";
            this.txtBonusPercent.SelectedText = "";
            this.txtBonusPercent.Size = new System.Drawing.Size(311, 21);
            this.txtBonusPercent.TabIndex = 37;
            // 
            // EmployeePlanForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(922, 504);
            this.Controls.Add(this.txtBonusPercent);
            this.Controls.Add(this.txtPlannedAmount);
            this.Controls.Add(this.txtPlannedQuantity);
            this.Controls.Add(this.txtPlannedHours);
            this.Controls.Add(this.cmbEmployee);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dtpMonth);
            this.Controls.Add(this.labelPremium);
            this.Controls.Add(this.labelAmount);
            this.Controls.Add(this.labelQuantity);
            this.Controls.Add(this.labelHours);
            this.Controls.Add(this.labelMonth);
            this.Controls.Add(this.labelEmployee);
            this.Name = "EmployeePlanForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "План выработки";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelEmployee;
        private System.Windows.Forms.Label labelMonth;
        private System.Windows.Forms.Label labelHours;
        private System.Windows.Forms.Label labelQuantity;
        private System.Windows.Forms.Label labelAmount;
        private System.Windows.Forms.Label labelPremium;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpMonth;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
        private Guna.UI2.WinForms.Guna2ComboBox cmbEmployee;
        private Guna.UI2.WinForms.Guna2TextBox txtPlannedHours;
        private Guna.UI2.WinForms.Guna2TextBox txtPlannedQuantity;
        private Guna.UI2.WinForms.Guna2TextBox txtPlannedAmount;
        private Guna.UI2.WinForms.Guna2TextBox txtBonusPercent;
    }
}