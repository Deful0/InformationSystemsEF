namespace InformationSystemsEF.Forms
{
    partial class FormBooks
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
            dgvBooks = new DataGridView();
            bookIdColumn = new DataGridViewTextBoxColumn();
            bookNameColumn = new DataGridViewTextBoxColumn();
            bookIsbnColumn = new DataGridViewTextBoxColumn();
            bookYearColumn = new DataGridViewTextBoxColumn();
            bookAvailableColumn = new DataGridViewCheckBoxColumn();
            bookBindingSource = new BindingSource(components);
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnBack = new Button();
            label2 = new Label();
            dgvAuthors = new DataGridView();
            authorIdColumn = new DataGridViewTextBoxColumn();
            authorNameColumn = new DataGridViewTextBoxColumn();
            authorBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bookBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAuthors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)authorBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 0;
            label1.Text = "Книги";
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AutoGenerateColumns = false;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Columns.AddRange(new DataGridViewColumn[] { bookIdColumn, bookNameColumn, bookIsbnColumn, bookYearColumn, bookAvailableColumn });
            dgvBooks.DataSource = bookBindingSource;
            dgvBooks.Location = new Point(12, 27);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(607, 224);
            dgvBooks.TabIndex = 1;
            // 
            // bookIdColumn
            // 
            bookIdColumn.DataPropertyName = "BookId";
            bookIdColumn.HeaderText = "ID";
            bookIdColumn.Name = "bookIdColumn";
            bookIdColumn.ReadOnly = true;
            // 
            // bookNameColumn
            // 
            bookNameColumn.DataPropertyName = "BookName";
            bookNameColumn.HeaderText = "Название";
            bookNameColumn.Name = "bookNameColumn";
            bookNameColumn.ReadOnly = true;
            // 
            // bookIsbnColumn
            // 
            bookIsbnColumn.DataPropertyName = "BookIsbn";
            bookIsbnColumn.HeaderText = "ISBN";
            bookIsbnColumn.Name = "bookIsbnColumn";
            bookIsbnColumn.ReadOnly = true;
            // 
            // bookYearColumn
            // 
            bookYearColumn.DataPropertyName = "BookYear";
            bookYearColumn.HeaderText = "Год";
            bookYearColumn.Name = "bookYearColumn";
            bookYearColumn.ReadOnly = true;
            // 
            // bookAvailableColumn
            // 
            bookAvailableColumn.DataPropertyName = "BookAvailable";
            bookAvailableColumn.HeaderText = "В наличии";
            bookAvailableColumn.Name = "bookAvailableColumn";
            bookAvailableColumn.ReadOnly = true;
            // 
            // bookBindingSource
            // 
            bookBindingSource.DataSource = typeof(MyEF.Entities.Book);
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(625, 27);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(139, 52);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(625, 85);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(139, 52);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(625, 143);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(139, 52);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(625, 201);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(139, 50);
            btnBack.TabIndex = 5;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 254);
            label2.Name = "label2";
            label2.Size = new Size(87, 15);
            label2.TabIndex = 6;
            label2.Text = "Авторы книги:";
            // 
            // dgvAuthors
            // 
            dgvAuthors.AllowUserToAddRows = false;
            dgvAuthors.AutoGenerateColumns = false;
            dgvAuthors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAuthors.Columns.AddRange(new DataGridViewColumn[] { authorIdColumn, authorNameColumn });
            dgvAuthors.DataSource = authorBindingSource;
            dgvAuthors.Location = new Point(12, 272);
            dgvAuthors.MultiSelect = false;
            dgvAuthors.Name = "dgvAuthors";
            dgvAuthors.ReadOnly = true;
            dgvAuthors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAuthors.Size = new Size(607, 260);
            dgvAuthors.TabIndex = 7;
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
            // FormBooks
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(773, 544);
            Controls.Add(dgvAuthors);
            Controls.Add(label2);
            Controls.Add(btnBack);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(dgvBooks);
            Controls.Add(label1);
            Name = "FormBooks";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Управление книгами";
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ((System.ComponentModel.ISupportInitialize)bookBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAuthors).EndInit();
            ((System.ComponentModel.ISupportInitialize)authorBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvBooks;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnBack;
        private Label label2;
        private DataGridView dgvAuthors;
        private BindingSource bookBindingSource;
        private BindingSource authorBindingSource;
        private DataGridViewTextBoxColumn bookIdColumn;
        private DataGridViewTextBoxColumn bookNameColumn;
        private DataGridViewTextBoxColumn bookIsbnColumn;
        private DataGridViewTextBoxColumn bookYearColumn;
        private DataGridViewCheckBoxColumn bookAvailableColumn;
        private DataGridViewTextBoxColumn authorIdColumn;
        private DataGridViewTextBoxColumn authorNameColumn;
    }
}