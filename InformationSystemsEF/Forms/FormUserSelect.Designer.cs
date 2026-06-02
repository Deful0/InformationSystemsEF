namespace InformationSystemsEF.Forms
{
    partial class FormUserSelect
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
            dgvUsers = new DataGridView();
            userIdColumn = new DataGridViewTextBoxColumn();
            userNameColumn = new DataGridViewTextBoxColumn();
            userEmailColumn = new DataGridViewTextBoxColumn();
            userPhoneColumn = new DataGridViewTextBoxColumn();
            userBindingSource = new BindingSource(components);
            btnSelect = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)userBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { userIdColumn, userNameColumn, userEmailColumn, userPhoneColumn });
            dgvUsers.DataSource = userBindingSource;
            dgvUsers.Location = new Point(12, 12);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(445, 121);
            dgvUsers.TabIndex = 0;
            // 
            // userIdColumn
            // 
            userIdColumn.DataPropertyName = "Id";
            userIdColumn.HeaderText = "ID";
            userIdColumn.Name = "userIdColumn";
            userIdColumn.ReadOnly = true;
            // 
            // userNameColumn
            // 
            userNameColumn.DataPropertyName = "Name";
            userNameColumn.HeaderText = "ФИО";
            userNameColumn.Name = "userNameColumn";
            userNameColumn.ReadOnly = true;
            // 
            // userEmailColumn
            // 
            userEmailColumn.DataPropertyName = "Email";
            userEmailColumn.HeaderText = "Email";
            userEmailColumn.Name = "userEmailColumn";
            userEmailColumn.ReadOnly = true;
            // 
            // userPhoneColumn
            // 
            userPhoneColumn.DataPropertyName = "Phone";
            userPhoneColumn.HeaderText = "Телефон";
            userPhoneColumn.Name = "userPhoneColumn";
            userPhoneColumn.ReadOnly = true;
            // 
            // userBindingSource
            // 
            userBindingSource.DataSource = typeof(MyEF.Entities.User);
            // 
            // btnSelect
            // 
            btnSelect.Location = new Point(463, 12);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(88, 54);
            btnSelect.TabIndex = 1;
            btnSelect.Text = "Выбрать";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(463, 72);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(88, 61);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // FormUserSelect
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(567, 148);
            Controls.Add(btnCancel);
            Controls.Add(btnSelect);
            Controls.Add(dgvUsers);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "FormUserSelect";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Выбор пользователя";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ((System.ComponentModel.ISupportInitialize)userBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvUsers;
        private DataGridViewTextBoxColumn userIdColumn;
        private DataGridViewTextBoxColumn userNameColumn;
        private DataGridViewTextBoxColumn userEmailColumn;
        private DataGridViewTextBoxColumn userPhoneColumn;
        private BindingSource userBindingSource;
        private Button btnSelect;
        private Button btnCancel;
    }
}