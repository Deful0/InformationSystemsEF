namespace InformationSystemsEF.Forms
{
    partial class FormRentEdit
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtRentId = new TextBox();
            cmbUser = new ComboBox();
            userBindingSource = new BindingSource(components);
            cmbBook = new ComboBox();
            bookBindingSource = new BindingSource(components);
            cmbWorker = new ComboBox();
            workerBindingSource = new BindingSource(components);
            dtpRentDate = new DateTimePicker();
            chkReturned = new CheckBox();
            dtpReturnDate = new DateTimePicker();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)userBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bookBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)workerBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 41);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 0;
            label1.Text = "ID аренды:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 76);
            label2.Name = "label2";
            label2.Size = new Size(87, 15);
            label2.TabIndex = 1;
            label2.Text = "Пользователь:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 121);
            label3.Name = "label3";
            label3.Size = new Size(42, 15);
            label3.TabIndex = 2;
            label3.Text = "Книга:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 212);
            label4.Name = "label4";
            label4.Size = new Size(79, 15);
            label4.TabIndex = 3;
            label4.Text = "Дата выдачи:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 283);
            label5.Name = "label5";
            label5.Size = new Size(86, 15);
            label5.TabIndex = 4;
            label5.Text = "Дата возврата:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 160);
            label6.Name = "label6";
            label6.Size = new Size(69, 15);
            label6.TabIndex = 5;
            label6.Text = "Сотрудник:";
            // 
            // txtRentId
            // 
            txtRentId.Location = new Point(139, 33);
            txtRentId.Name = "txtRentId";
            txtRentId.ReadOnly = true;
            txtRentId.Size = new Size(200, 23);
            txtRentId.TabIndex = 6;
            // 
            // cmbUser
            // 
            cmbUser.DataSource = userBindingSource;
            cmbUser.DisplayMember = "Name";
            cmbUser.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUser.FormattingEnabled = true;
            cmbUser.Location = new Point(139, 68);
            cmbUser.Name = "cmbUser";
            cmbUser.Size = new Size(200, 23);
            cmbUser.TabIndex = 7;
            cmbUser.ValueMember = "Id";
            // 
            // cmbBook
            // 
            cmbBook.DataSource = bookBindingSource;
            cmbBook.DisplayMember = "BookName";
            cmbBook.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBook.FormattingEnabled = true;
            cmbBook.Location = new Point(139, 113);
            cmbBook.Name = "cmbBook";
            cmbBook.Size = new Size(200, 23);
            cmbBook.TabIndex = 8;
            cmbBook.ValueMember = "BookId";
            // 
            // cmbWorker
            // 
            cmbWorker.DataSource = workerBindingSource;
            cmbWorker.DisplayMember = "Name";
            cmbWorker.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWorker.FormattingEnabled = true;
            cmbWorker.Location = new Point(139, 152);
            cmbWorker.Name = "cmbWorker";
            cmbWorker.Size = new Size(200, 23);
            cmbWorker.TabIndex = 9;
            cmbWorker.ValueMember = "Id";
            // 
            // dtpRentDate
            // 
            dtpRentDate.Location = new Point(139, 204);
            dtpRentDate.Name = "dtpRentDate";
            dtpRentDate.Size = new Size(200, 23);
            dtpRentDate.TabIndex = 10;
            // 
            // chkReturned
            // 
            chkReturned.AutoSize = true;
            chkReturned.Location = new Point(139, 245);
            chkReturned.Name = "chkReturned";
            chkReturned.Size = new Size(128, 19);
            chkReturned.TabIndex = 11;
            chkReturned.Text = "Книга возвращена";
            chkReturned.UseVisualStyleBackColor = true;
            chkReturned.Click += chkReturned_CheckedChanged;
            // 
            // dtpReturnDate
            // 
            dtpReturnDate.Location = new Point(139, 275);
            dtpReturnDate.Name = "dtpReturnDate";
            dtpReturnDate.Size = new Size(200, 23);
            dtpReturnDate.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(12, 335);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(142, 60);
            btnSave.TabIndex = 13;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(209, 335);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(141, 60);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormRentEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(362, 407);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(dtpReturnDate);
            Controls.Add(chkReturned);
            Controls.Add(dtpRentDate);
            Controls.Add(cmbWorker);
            Controls.Add(cmbBook);
            Controls.Add(cmbUser);
            Controls.Add(txtRentId);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormRentEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Редактирование аренды";
            ((System.ComponentModel.ISupportInitialize)userBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)bookBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)workerBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtRentId;
        private ComboBox cmbUser;
        private ComboBox cmbBook;
        private ComboBox cmbWorker;
        private DateTimePicker dtpRentDate;
        private CheckBox chkReturned;
        private DateTimePicker dtpReturnDate;
        private Button btnSave;
        private Button btnCancel;
        private BindingSource userBindingSource;
        private BindingSource bookBindingSource;
        private BindingSource workerBindingSource;
    }
}