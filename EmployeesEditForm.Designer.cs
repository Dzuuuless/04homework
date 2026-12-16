namespace PayrollSystem.Forms
{
    partial class EmployeeEditForm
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
            this.lblLast = new System.Windows.Forms.Label();
            this.lblFirst = new System.Windows.Forms.Label();
            this.lblMiddle = new System.Windows.Forms.Label();
            this.Position = new System.Windows.Forms.Label();
            this.lblPayment = new System.Windows.Forms.Label();
            this.lblHourly = new System.Windows.Forms.Label();
            this.lblPiece = new System.Windows.Forms.Label();
            this.lblSchedule = new System.Windows.Forms.Label();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            this.cmbPosition = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbPayment = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbSchedule = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtMiddle = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtFirst = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtLast = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtHourly = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPiece = new Guna.UI2.WinForms.Guna2TextBox();
            this.SuspendLayout();
            // 
            // lblLast
            // 
            this.lblLast.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblLast.AutoSize = true;
            this.lblLast.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLast.Location = new System.Drawing.Point(473, 115);
            this.lblLast.Name = "lblLast";
            this.lblLast.Size = new System.Drawing.Size(104, 25);
            this.lblLast.TabIndex = 0;
            this.lblLast.Text = "Фамилия:";
            // 
            // lblFirst
            // 
            this.lblFirst.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblFirst.AutoSize = true;
            this.lblFirst.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblFirst.Location = new System.Drawing.Point(473, 174);
            this.lblFirst.Name = "lblFirst";
            this.lblFirst.Size = new System.Drawing.Size(62, 26);
            this.lblFirst.TabIndex = 2;
            this.lblFirst.Text = "Имя:";
            // 
            // lblMiddle
            // 
            this.lblMiddle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblMiddle.AutoSize = true;
            this.lblMiddle.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMiddle.Location = new System.Drawing.Point(473, 237);
            this.lblMiddle.Name = "lblMiddle";
            this.lblMiddle.Size = new System.Drawing.Size(107, 25);
            this.lblMiddle.TabIndex = 3;
            this.lblMiddle.Text = "Отчество:";
            // 
            // Position
            // 
            this.Position.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Position.AutoSize = true;
            this.Position.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Position.Location = new System.Drawing.Point(473, 301);
            this.Position.Name = "Position";
            this.Position.Size = new System.Drawing.Size(124, 25);
            this.Position.TabIndex = 6;
            this.Position.Text = "Должность:";
            // 
            // lblPayment
            // 
            this.lblPayment.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblPayment.AutoSize = true;
            this.lblPayment.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblPayment.Location = new System.Drawing.Point(473, 366);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Size = new System.Drawing.Size(155, 25);
            this.lblPayment.TabIndex = 8;
            this.lblPayment.Text = "Форма оплаты:";
            // 
            // lblHourly
            // 
            this.lblHourly.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblHourly.AutoSize = true;
            this.lblHourly.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblHourly.Location = new System.Drawing.Point(473, 431);
            this.lblHourly.Name = "lblHourly";
            this.lblHourly.Size = new System.Drawing.Size(146, 25);
            this.lblHourly.TabIndex = 10;
            this.lblHourly.Text = "Ставка за час:";
            // 
            // lblPiece
            // 
            this.lblPiece.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblPiece.AutoSize = true;
            this.lblPiece.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblPiece.Location = new System.Drawing.Point(473, 505);
            this.lblPiece.Name = "lblPiece";
            this.lblPiece.Size = new System.Drawing.Size(105, 25);
            this.lblPiece.TabIndex = 12;
            this.lblPiece.Text = "Расценка:";
            // 
            // lblSchedule
            // 
            this.lblSchedule.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblSchedule.AutoSize = true;
            this.lblSchedule.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSchedule.Location = new System.Drawing.Point(473, 585);
            this.lblSchedule.Name = "lblSchedule";
            this.lblSchedule.Size = new System.Drawing.Size(169, 25);
            this.lblSchedule.TabIndex = 16;
            this.lblSchedule.Text = "Рабочий график:";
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
            this.btnSave.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(479, 699);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(248, 82);
            this.btnSave.TabIndex = 18;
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
            this.btnCancel.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.Location = new System.Drawing.Point(969, 699);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(248, 82);
            this.btnCancel.TabIndex = 19;
            this.btnCancel.Text = "Отмена";
            // 
            // cmbPosition
            // 
            this.cmbPosition.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmbPosition.BackColor = System.Drawing.Color.Transparent;
            this.cmbPosition.BorderColor = System.Drawing.Color.Black;
            this.cmbPosition.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPosition.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPosition.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPosition.Font = new System.Drawing.Font("Times New Roman", 14F);
            this.cmbPosition.ForeColor = System.Drawing.Color.Black;
            this.cmbPosition.ItemHeight = 30;
            this.cmbPosition.Location = new System.Drawing.Point(751, 301);
            this.cmbPosition.Name = "cmbPosition";
            this.cmbPosition.Size = new System.Drawing.Size(466, 36);
            this.cmbPosition.TabIndex = 27;
            // 
            // cmbPayment
            // 
            this.cmbPayment.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmbPayment.BackColor = System.Drawing.Color.Transparent;
            this.cmbPayment.BorderColor = System.Drawing.Color.Black;
            this.cmbPayment.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPayment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPayment.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPayment.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPayment.Font = new System.Drawing.Font("Times New Roman", 14F);
            this.cmbPayment.ForeColor = System.Drawing.Color.Black;
            this.cmbPayment.ItemHeight = 30;
            this.cmbPayment.Location = new System.Drawing.Point(751, 366);
            this.cmbPayment.Name = "cmbPayment";
            this.cmbPayment.Size = new System.Drawing.Size(466, 36);
            this.cmbPayment.TabIndex = 28;
            // 
            // cmbSchedule
            // 
            this.cmbSchedule.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmbSchedule.BackColor = System.Drawing.Color.Transparent;
            this.cmbSchedule.BorderColor = System.Drawing.Color.Black;
            this.cmbSchedule.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbSchedule.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSchedule.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSchedule.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSchedule.Font = new System.Drawing.Font("Times New Roman", 14F);
            this.cmbSchedule.ForeColor = System.Drawing.Color.Black;
            this.cmbSchedule.ItemHeight = 30;
            this.cmbSchedule.Location = new System.Drawing.Point(751, 585);
            this.cmbSchedule.Name = "cmbSchedule";
            this.cmbSchedule.Size = new System.Drawing.Size(466, 36);
            this.cmbSchedule.TabIndex = 29;
            // 
            // txtMiddle
            // 
            this.txtMiddle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtMiddle.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtMiddle.BorderColor = System.Drawing.Color.Black;
            this.txtMiddle.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMiddle.DefaultText = "";
            this.txtMiddle.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtMiddle.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtMiddle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMiddle.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMiddle.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMiddle.Font = new System.Drawing.Font("Times New Roman", 16F);
            this.txtMiddle.ForeColor = System.Drawing.Color.Black;
            this.txtMiddle.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMiddle.Location = new System.Drawing.Point(751, 237);
            this.txtMiddle.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtMiddle.Name = "txtMiddle";
            this.txtMiddle.PasswordChar = '\0';
            this.txtMiddle.PlaceholderForeColor = System.Drawing.Color.Black;
            this.txtMiddle.PlaceholderText = "";
            this.txtMiddle.SelectedText = "";
            this.txtMiddle.Size = new System.Drawing.Size(466, 33);
            this.txtMiddle.TabIndex = 30;
            // 
            // txtFirst
            // 
            this.txtFirst.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFirst.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtFirst.BorderColor = System.Drawing.Color.Black;
            this.txtFirst.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFirst.DefaultText = "";
            this.txtFirst.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtFirst.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtFirst.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFirst.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFirst.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFirst.Font = new System.Drawing.Font("Times New Roman", 16F);
            this.txtFirst.ForeColor = System.Drawing.Color.Black;
            this.txtFirst.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFirst.Location = new System.Drawing.Point(751, 178);
            this.txtFirst.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtFirst.Name = "txtFirst";
            this.txtFirst.PasswordChar = '\0';
            this.txtFirst.PlaceholderForeColor = System.Drawing.Color.Black;
            this.txtFirst.PlaceholderText = "";
            this.txtFirst.SelectedText = "";
            this.txtFirst.Size = new System.Drawing.Size(466, 33);
            this.txtFirst.TabIndex = 31;
            // 
            // txtLast
            // 
            this.txtLast.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtLast.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtLast.BorderColor = System.Drawing.Color.Black;
            this.txtLast.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLast.DefaultText = "";
            this.txtLast.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtLast.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtLast.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtLast.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtLast.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtLast.Font = new System.Drawing.Font("Times New Roman", 16F);
            this.txtLast.ForeColor = System.Drawing.Color.Black;
            this.txtLast.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtLast.Location = new System.Drawing.Point(751, 115);
            this.txtLast.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtLast.Name = "txtLast";
            this.txtLast.PasswordChar = '\0';
            this.txtLast.PlaceholderForeColor = System.Drawing.Color.Black;
            this.txtLast.PlaceholderText = "";
            this.txtLast.SelectedText = "";
            this.txtLast.Size = new System.Drawing.Size(466, 33);
            this.txtLast.TabIndex = 32;
            // 
            // txtHourly
            // 
            this.txtHourly.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtHourly.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtHourly.BorderColor = System.Drawing.Color.Black;
            this.txtHourly.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtHourly.DefaultText = "";
            this.txtHourly.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtHourly.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtHourly.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtHourly.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtHourly.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtHourly.Font = new System.Drawing.Font("Times New Roman", 16F);
            this.txtHourly.ForeColor = System.Drawing.Color.Black;
            this.txtHourly.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtHourly.Location = new System.Drawing.Point(751, 431);
            this.txtHourly.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtHourly.Name = "txtHourly";
            this.txtHourly.PasswordChar = '\0';
            this.txtHourly.PlaceholderText = "";
            this.txtHourly.SelectedText = "";
            this.txtHourly.Size = new System.Drawing.Size(466, 33);
            this.txtHourly.TabIndex = 33;
            // 
            // txtPiece
            // 
            this.txtPiece.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPiece.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtPiece.BorderColor = System.Drawing.Color.Black;
            this.txtPiece.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPiece.DefaultText = "";
            this.txtPiece.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPiece.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPiece.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPiece.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPiece.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPiece.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtPiece.ForeColor = System.Drawing.Color.Black;
            this.txtPiece.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPiece.Location = new System.Drawing.Point(751, 509);
            this.txtPiece.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtPiece.Name = "txtPiece";
            this.txtPiece.PasswordChar = '\0';
            this.txtPiece.PlaceholderText = "";
            this.txtPiece.SelectedText = "";
            this.txtPiece.Size = new System.Drawing.Size(466, 33);
            this.txtPiece.TabIndex = 34;
            // 
            // EmployeeEditForm
            // 
            this.ClientSize = new System.Drawing.Size(1678, 1015);
            this.Controls.Add(this.txtPiece);
            this.Controls.Add(this.txtHourly);
            this.Controls.Add(this.txtLast);
            this.Controls.Add(this.txtFirst);
            this.Controls.Add(this.txtMiddle);
            this.Controls.Add(this.cmbSchedule);
            this.Controls.Add(this.cmbPayment);
            this.Controls.Add(this.cmbPosition);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblSchedule);
            this.Controls.Add(this.lblPiece);
            this.Controls.Add(this.lblHourly);
            this.Controls.Add(this.lblPayment);
            this.Controls.Add(this.Position);
            this.Controls.Add(this.lblMiddle);
            this.Controls.Add(this.lblFirst);
            this.Controls.Add(this.lblLast);
            this.Name = "EmployeeEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Редактирование сотрудника";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLast;
        private System.Windows.Forms.Label lblFirst;
        private System.Windows.Forms.Label lblMiddle;
        private System.Windows.Forms.Label Position;
        private System.Windows.Forms.Label lblPayment;
        private System.Windows.Forms.Label lblHourly;
        private System.Windows.Forms.Label lblPiece;
        private System.Windows.Forms.Label lblSchedule;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPosition;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPayment;
        private Guna.UI2.WinForms.Guna2ComboBox cmbSchedule;
        private Guna.UI2.WinForms.Guna2TextBox txtMiddle;
        private Guna.UI2.WinForms.Guna2TextBox txtFirst;
        private Guna.UI2.WinForms.Guna2TextBox txtLast;
        private Guna.UI2.WinForms.Guna2TextBox txtHourly;
        private Guna.UI2.WinForms.Guna2TextBox txtPiece;
    }
}