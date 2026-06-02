namespace InformationSystemsEF.Forms
{
    partial class FormUserEdit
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
            components = new System.ComponentModel.Container();
            txtName = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtLogin = new TextBox();
            txtPassword = new TextBox();
            dtpRegistration = new DateTimePicker();
            numAge = new NumericUpDown();
            cmbRole = new ComboBox();
            roleBindingSource = new BindingSource(components);
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)roleBindingSource).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(150, 29);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 23);
            txtName.TabIndex = 0;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(150, 70);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 23);
            txtEmail.TabIndex = 1;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(150, 111);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(200, 23);
            txtPhone.TabIndex = 2;
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(150, 195);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(200, 23);
            txtLogin.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(150, 234);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(200, 23);
            txtPassword.TabIndex = 4;
            // 
            // dtpRegistration
            // 
            dtpRegistration.Location = new Point(150, 151);
            dtpRegistration.Name = "dtpRegistration";
            dtpRegistration.Size = new Size(200, 23);
            dtpRegistration.TabIndex = 5;
            // 
            // numAge
            // 
            numAge.Location = new Point(150, 263);
            numAge.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            numAge.Name = "numAge";
            numAge.Size = new Size(200, 23);
            numAge.TabIndex = 6;
            // 
            // cmbRole
            // 
            cmbRole.DataSource = roleBindingSource;
            cmbRole.DisplayMember = "Title";
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(150, 292);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(200, 23);
            cmbRole.TabIndex = 7;
            cmbRole.ValueMember = "Id";
            // 
            // roleBindingSource
            // 
            roleBindingSource.DataSource = typeof(MyEF.Entities.Role);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 37);
            label1.Name = "label1";
            label1.Size = new Size(37, 15);
            label1.TabIndex = 8;
            label1.Text = "ФИО:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 78);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 9;
            label2.Text = "Email:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 119);
            label3.Name = "label3";
            label3.Size = new Size(59, 15);
            label3.TabIndex = 10;
            label3.Text = "Телефон:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 159);
            label4.Name = "label4";
            label4.Size = new Size(108, 15);
            label4.TabIndex = 11;
            label4.Text = "Дата регистрации:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(29, 203);
            label5.Name = "label5";
            label5.Size = new Size(44, 15);
            label5.TabIndex = 12;
            label5.Text = "Логин:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(29, 242);
            label6.Name = "label6";
            label6.Size = new Size(52, 15);
            label6.TabIndex = 13;
            label6.Text = "Пароль:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(29, 271);
            label7.Name = "label7";
            label7.Size = new Size(53, 15);
            label7.TabIndex = 14;
            label7.Text = "Возраст:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(29, 300);
            label8.Name = "label8";
            label8.Size = new Size(37, 15);
            label8.TabIndex = 15;
            label8.Text = "Роль:";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(30, 348);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(107, 74);
            btnSave.TabIndex = 16;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(243, 348);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(107, 74);
            btnCancel.TabIndex = 17;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormUserEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(374, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbRole);
            Controls.Add(numAge);
            Controls.Add(dtpRegistration);
            Controls.Add(txtPassword);
            Controls.Add(txtLogin);
            Controls.Add(txtPhone);
            Controls.Add(txtEmail);
            Controls.Add(txtName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormUserEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Редактирование пользователя";
            ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
            ((System.ComponentModel.ISupportInitialize)roleBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private DateTimePicker dtpRegistration;
        private NumericUpDown numAge;
        private ComboBox cmbRole;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Button btnSave;
        private Button btnCancel;
        private BindingSource roleBindingSource;
    }
}