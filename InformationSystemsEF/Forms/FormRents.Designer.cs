namespace InformationSystemsEF.Forms
{
    partial class FormRents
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
            dgvRents = new DataGridView();
            rentIdColumn = new DataGridViewTextBoxColumn();
            rentDateColumn = new DataGridViewTextBoxColumn();
            returnDateColumn = new DataGridViewTextBoxColumn();
            userNameColumn = new DataGridViewTextBoxColumn();
            bookNameColumn = new DataGridViewTextBoxColumn();
            workerNameColumn = new DataGridViewTextBoxColumn();
            rentBindingSource = new BindingSource(components);
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rentBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(120, 15);
            label1.TabIndex = 0;
            label1.Text = "Список аренды книг";
            // 
            // dgvRents
            // 
            dgvRents.AllowUserToAddRows = false;
            dgvRents.AutoGenerateColumns = false;
            dgvRents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRents.Columns.AddRange(new DataGridViewColumn[] { rentIdColumn, rentDateColumn, returnDateColumn, userNameColumn, bookNameColumn, workerNameColumn });
            dgvRents.DataSource = rentBindingSource;
            dgvRents.Location = new Point(12, 27);
            dgvRents.MultiSelect = false;
            dgvRents.Name = "dgvRents";
            dgvRents.ReadOnly = true;
            dgvRents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRents.Size = new Size(645, 284);
            dgvRents.TabIndex = 1;
            // 
            // rentIdColumn
            // 
            rentIdColumn.DataPropertyName = "RentId";
            rentIdColumn.HeaderText = "ID";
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
            // userNameColumn
            // 
            userNameColumn.DataPropertyName = "UserName";
            userNameColumn.HeaderText = "Пользователь";
            userNameColumn.Name = "userNameColumn";
            userNameColumn.ReadOnly = true;
            // 
            // bookNameColumn
            // 
            bookNameColumn.DataPropertyName = "BookName";
            bookNameColumn.HeaderText = "Книга";
            bookNameColumn.Name = "bookNameColumn";
            bookNameColumn.ReadOnly = true;
            // 
            // workerNameColumn
            // 
            workerNameColumn.DataPropertyName = "WorkerName";
            workerNameColumn.HeaderText = "Сотрудник";
            workerNameColumn.Name = "workerNameColumn";
            workerNameColumn.ReadOnly = true;
            // 
            // rentBindingSource
            // 
            rentBindingSource.DataSource = typeof(MyEF.Entities.Rent);
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(673, 27);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(115, 49);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(673, 82);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(115, 49);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(673, 137);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(115, 49);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(673, 192);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(115, 49);
            btnBack.TabIndex = 5;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // FormRents
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 326);
            Controls.Add(btnBack);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(dgvRents);
            Controls.Add(label1);
            Name = "FormRents";
            StartPosition = FormStartPosition.CenterParent;
            Text = "\"Аренда книг";
            ((System.ComponentModel.ISupportInitialize)dgvRents).EndInit();
            ((System.ComponentModel.ISupportInitialize)rentBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvRents;
        private BindingSource rentBindingSource;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnBack;
        private DataGridViewTextBoxColumn rentIdColumn;
        private DataGridViewTextBoxColumn rentDateColumn;
        private DataGridViewTextBoxColumn returnDateColumn;
        private DataGridViewTextBoxColumn userNameColumn;
        private DataGridViewTextBoxColumn bookNameColumn;
        private DataGridViewTextBoxColumn workerNameColumn;
    }
}