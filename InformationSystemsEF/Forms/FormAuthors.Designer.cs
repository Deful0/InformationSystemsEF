namespace InformationSystemsEF.Forms
{
    partial class FormAuthors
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
            dgvAuthors = new DataGridView();
            authorIdColumn = new DataGridViewTextBoxColumn();
            authorNameColumn = new DataGridViewTextBoxColumn();
            authorBindingSource = new BindingSource(components);
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAuthors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)authorBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(95, 15);
            label1.TabIndex = 0;
            label1.Text = "Список авторов";
            // 
            // dgvAuthors
            // 
            dgvAuthors.AllowUserToAddRows = false;
            dgvAuthors.AutoGenerateColumns = false;
            dgvAuthors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAuthors.Columns.AddRange(new DataGridViewColumn[] { authorIdColumn, authorNameColumn });
            dgvAuthors.DataSource = authorBindingSource;
            dgvAuthors.Location = new Point(12, 27);
            dgvAuthors.MultiSelect = false;
            dgvAuthors.Name = "dgvAuthors";
            dgvAuthors.ReadOnly = true;
            dgvAuthors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAuthors.Size = new Size(664, 411);
            dgvAuthors.TabIndex = 1;
            // 
            // authorIdColumn
            // 
            authorIdColumn.DataPropertyName = "AuthorId";
            authorIdColumn.HeaderText = "ID";
            authorIdColumn.Name = "authorIdColumn";
            authorIdColumn.ReadOnly = true;
            // 
            // authorNameColumn
            // 
            authorNameColumn.DataPropertyName = "AuthorName";
            authorNameColumn.HeaderText = "Имя автора";
            authorNameColumn.Name = "authorNameColumn";
            authorNameColumn.ReadOnly = true;
            // 
            // authorBindingSource
            // 
            authorBindingSource.DataSource = typeof(MyEF.Entities.Author);
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(682, 27);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(106, 44);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(682, 77);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(106, 44);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(682, 127);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(106, 44);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(682, 177);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(106, 44);
            btnBack.TabIndex = 5;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // FormAuthors
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(dgvAuthors);
            Controls.Add(label1);
            Name = "FormAuthors";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Управление авторами";
            ((System.ComponentModel.ISupportInitialize)dgvAuthors).EndInit();
            ((System.ComponentModel.ISupportInitialize)authorBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvAuthors;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnBack;
        private BindingSource authorBindingSource;
        private DataGridViewTextBoxColumn authorIdColumn;
        private DataGridViewTextBoxColumn authorNameColumn;
    }
}