namespace InformationSystemsEF.Forms
{
    partial class FormUsers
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
            dgvUsers = new DataGridView();
            idColumn = new DataGridViewTextBoxColumn();
            nameColumn = new DataGridViewTextBoxColumn();
            emailColumn = new DataGridViewTextBoxColumn();
            phoneColumn = new DataGridViewTextBoxColumn();
            registrationColumn = new DataGridViewTextBoxColumn();
            loginColumn = new DataGridViewTextBoxColumn();
            ageColumn = new DataGridViewTextBoxColumn();
            roleColumn = new DataGridViewTextBoxColumn();
            userBindingSource = new BindingSource(components);
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnMakeVip = new Button();
            btnRemoveVip = new Button();
            btnBack = new Button();
            lblVipStatus = new Label();
            label2 = new Label();
            dgvRents = new DataGridView();
            rentIdColumn = new DataGridViewTextBoxColumn();
            rentDateColumn = new DataGridViewTextBoxColumn();
            returnDateColumn = new DataGridViewTextBoxColumn();
            rentBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)userBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rentBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(85, 15);
            label1.TabIndex = 0;
            label1.Text = "Пользователи";
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { idColumn, nameColumn, emailColumn, phoneColumn, registrationColumn, loginColumn, ageColumn, roleColumn });
            dgvUsers.DataSource = userBindingSource;
            dgvUsers.Location = new Point(12, 27);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(531, 289);
            dgvUsers.TabIndex = 1;
            // 
            // idColumn
            // 
            idColumn.DataPropertyName = "Id";
            idColumn.HeaderText = "ID";
            idColumn.Name = "idColumn";
            idColumn.ReadOnly = true;
            // 
            // nameColumn
            // 
            nameColumn.DataPropertyName = "Name";
            nameColumn.HeaderText = "ФИО";
            nameColumn.Name = "nameColumn";
            nameColumn.ReadOnly = true;
            // 
            // emailColumn
            // 
            emailColumn.DataPropertyName = "Email";
            emailColumn.HeaderText = "Email";
            emailColumn.Name = "emailColumn";
            emailColumn.ReadOnly = true;
            // 
            // phoneColumn
            // 
            phoneColumn.DataPropertyName = "Phone";
            phoneColumn.HeaderText = "Телефон";
            phoneColumn.Name = "phoneColumn";
            phoneColumn.ReadOnly = true;
            // 
            // registrationColumn
            // 
            registrationColumn.DataPropertyName = "RegistrationDate";
            registrationColumn.HeaderText = "Дата регистрации";
            registrationColumn.Name = "registrationColumn";
            registrationColumn.ReadOnly = true;
            // 
            // loginColumn
            // 
            loginColumn.DataPropertyName = "Login";
            loginColumn.HeaderText = "Логин";
            loginColumn.Name = "loginColumn";
            loginColumn.ReadOnly = true;
            // 
            // ageColumn
            // 
            ageColumn.DataPropertyName = "Age";
            ageColumn.HeaderText = "Возраст";
            ageColumn.Name = "ageColumn";
            ageColumn.ReadOnly = true;
            // 
            // roleColumn
            // 
            roleColumn.DataPropertyName = "Role";
            roleColumn.HeaderText = "Роль";
            roleColumn.Name = "roleColumn";
            roleColumn.ReadOnly = true;
            // 
            // userBindingSource
            // 
            userBindingSource.DataSource = typeof(MyEF.Entities.User);
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(549, 27);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(118, 53);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(549, 86);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(118, 53);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(549, 145);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(118, 53);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnMakeVip
            // 
            btnMakeVip.Location = new Point(549, 204);
            btnMakeVip.Name = "btnMakeVip";
            btnMakeVip.Size = new Size(118, 53);
            btnMakeVip.TabIndex = 5;
            btnMakeVip.Text = "Сделать VIP";
            btnMakeVip.UseVisualStyleBackColor = true;
            btnMakeVip.Click += btnMakeVip_Click;
            // 
            // btnRemoveVip
            // 
            btnRemoveVip.Location = new Point(673, 204);
            btnRemoveVip.Name = "btnRemoveVip";
            btnRemoveVip.Size = new Size(118, 53);
            btnRemoveVip.TabIndex = 6;
            btnRemoveVip.Text = "Снять VIP";
            btnRemoveVip.UseVisualStyleBackColor = true;
            btnRemoveVip.Click += btnRemoveVip_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(549, 263);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(118, 53);
            btnBack.TabIndex = 7;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // lblVipStatus
            // 
            lblVipStatus.AutoSize = true;
            lblVipStatus.Location = new Point(673, 183);
            lblVipStatus.Name = "lblVipStatus";
            lblVipStatus.Size = new Size(85, 15);
            lblVipStatus.TabIndex = 8;
            lblVipStatus.Text = "VIP статус: нет";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 329);
            label2.Name = "label2";
            label2.Size = new Size(156, 15);
            label2.TabIndex = 9;
            label2.Text = "Аренда книг пользователя:";
            // 
            // dgvRents
            // 
            dgvRents.AllowUserToAddRows = false;
            dgvRents.AutoGenerateColumns = false;
            dgvRents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRents.Columns.AddRange(new DataGridViewColumn[] { rentIdColumn, rentDateColumn, returnDateColumn });
            dgvRents.DataSource = rentBindingSource;
            dgvRents.Location = new Point(12, 347);
            dgvRents.MultiSelect = false;
            dgvRents.Name = "dgvRents";
            dgvRents.ReadOnly = true;
            dgvRents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRents.Size = new Size(531, 181);
            dgvRents.TabIndex = 10;
            // 
            // rentIdColumn
            // 
            rentIdColumn.DataPropertyName = "RentId";
            rentIdColumn.HeaderText = "ID аренды";
            rentIdColumn.Name = "rentIdColumn";
            rentIdColumn.ReadOnly = true;
            // 
            // rentDateColumn
            // 
            rentDateColumn.DataPropertyName = "RentDate";
            rentDateColumn.HeaderText = "Дата выдачи";
            rentDateColumn.Name = "rentDateColumn";
            rentDateColumn.ReadOnly = true;
            // 
            // returnDateColumn
            // 
            returnDateColumn.DataPropertyName = "ReturnDate";
            returnDateColumn.HeaderText = "Дата возврата";
            returnDateColumn.Name = "returnDateColumn";
            returnDateColumn.ReadOnly = true;
            // 
            // rentBindingSource
            // 
            rentBindingSource.DataSource = typeof(MyEF.Entities.Rent);
            // 
            // FormUsers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 536);
            Controls.Add(dgvRents);
            Controls.Add(label2);
            Controls.Add(lblVipStatus);
            Controls.Add(btnBack);
            Controls.Add(btnRemoveVip);
            Controls.Add(btnMakeVip);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(dgvUsers);
            Controls.Add(label1);
            Name = "FormUsers";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Управление пользователями";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ((System.ComponentModel.ISupportInitialize)userBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRents).EndInit();
            ((System.ComponentModel.ISupportInitialize)rentBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvUsers;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnMakeVip;
        private Button btnRemoveVip;
        private Button btnBack;
        private Label lblVipStatus;
        private Label label2;
        private DataGridView dgvRents;
        private BindingSource userBindingSource;
        private BindingSource rentBindingSource;
        private DataGridViewTextBoxColumn idColumn;
        private DataGridViewTextBoxColumn nameColumn;
        private DataGridViewTextBoxColumn emailColumn;
        private DataGridViewTextBoxColumn phoneColumn;
        private DataGridViewTextBoxColumn registrationColumn;
        private DataGridViewTextBoxColumn loginColumn;
        private DataGridViewTextBoxColumn ageColumn;
        private DataGridViewTextBoxColumn roleColumn;
        private DataGridViewTextBoxColumn rentIdColumn;
        private DataGridViewTextBoxColumn rentDateColumn;
        private DataGridViewTextBoxColumn returnDateColumn;
    }
}