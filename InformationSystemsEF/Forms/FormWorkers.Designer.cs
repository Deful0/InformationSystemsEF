namespace InformationSystemsEF.Forms
{
    partial class FormWorkers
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
            dgvWorkers = new DataGridView();
            workerIdColumn = new DataGridViewTextBoxColumn();
            workerNameColumn = new DataGridViewTextBoxColumn();
            workerEmailColumn = new DataGridViewTextBoxColumn();
            workerPhoneColumn = new DataGridViewTextBoxColumn();
            workerPositionColumn = new DataGridViewTextBoxColumn();
            workerRegistrationColumn = new DataGridViewTextBoxColumn();
            workerBindingSource = new BindingSource(components);
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvWorkers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)workerBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(73, 15);
            label1.TabIndex = 0;
            label1.Text = "Сотрудники";
            // 
            // dgvWorkers
            // 
            dgvWorkers.AllowUserToAddRows = false;
            dgvWorkers.AutoGenerateColumns = false;
            dgvWorkers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWorkers.Columns.AddRange(new DataGridViewColumn[] { workerIdColumn, workerNameColumn, workerEmailColumn, workerPhoneColumn, workerPositionColumn, workerRegistrationColumn });
            dgvWorkers.DataSource = workerBindingSource;
            dgvWorkers.Location = new Point(12, 27);
            dgvWorkers.MultiSelect = false;
            dgvWorkers.Name = "dgvWorkers";
            dgvWorkers.ReadOnly = true;
            dgvWorkers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWorkers.Size = new Size(648, 411);
            dgvWorkers.TabIndex = 1;
            // 
            // workerIdColumn
            // 
            workerIdColumn.DataPropertyName = "Id";
            workerIdColumn.HeaderText = "ID";
            workerIdColumn.Name = "workerIdColumn";
            workerIdColumn.ReadOnly = true;
            // 
            // workerNameColumn
            // 
            workerNameColumn.DataPropertyName = "Name";
            workerNameColumn.HeaderText = "ФИО";
            workerNameColumn.Name = "workerNameColumn";
            workerNameColumn.ReadOnly = true;
            // 
            // workerEmailColumn
            // 
            workerEmailColumn.DataPropertyName = "Email";
            workerEmailColumn.HeaderText = "Email";
            workerEmailColumn.Name = "workerEmailColumn";
            workerEmailColumn.ReadOnly = true;
            // 
            // workerPhoneColumn
            // 
            workerPhoneColumn.DataPropertyName = "Phone";
            workerPhoneColumn.HeaderText = "Телефон";
            workerPhoneColumn.Name = "workerPhoneColumn";
            workerPhoneColumn.ReadOnly = true;
            // 
            // workerPositionColumn
            // 
            workerPositionColumn.DataPropertyName = "Position";
            workerPositionColumn.HeaderText = "Должность";
            workerPositionColumn.Name = "workerPositionColumn";
            workerPositionColumn.ReadOnly = true;
            // 
            // workerRegistrationColumn
            // 
            workerRegistrationColumn.DataPropertyName = "RegistrationDate";
            workerRegistrationColumn.HeaderText = "Дата регистрации";
            workerRegistrationColumn.Name = "workerRegistrationColumn";
            workerRegistrationColumn.ReadOnly = true;
            // 
            // workerBindingSource
            // 
            workerBindingSource.DataSource = typeof(MyEF.Entities.Worker);
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(666, 27);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(126, 61);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(666, 94);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(126, 61);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(666, 161);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(126, 61);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(666, 228);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(126, 61);
            btnBack.TabIndex = 5;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // FormWorkers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(dgvWorkers);
            Controls.Add(label1);
            Name = "FormWorkers";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Управление сотрудниками";
            ((System.ComponentModel.ISupportInitialize)dgvWorkers).EndInit();
            ((System.ComponentModel.ISupportInitialize)workerBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvWorkers;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnBack;
        private BindingSource workerBindingSource;
        private DataGridViewTextBoxColumn workerIdColumn;
        private DataGridViewTextBoxColumn workerNameColumn;
        private DataGridViewTextBoxColumn workerEmailColumn;
        private DataGridViewTextBoxColumn workerPhoneColumn;
        private DataGridViewTextBoxColumn workerPositionColumn;
        private DataGridViewTextBoxColumn workerRegistrationColumn;
    }
}