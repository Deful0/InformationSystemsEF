namespace InformationSystemsEF.Forms
{
    partial class FormBookEdit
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
            txtBookName = new TextBox();
            txtIsbn = new TextBox();
            numYear = new NumericUpDown();
            chkAvailable = new CheckBox();
            label4 = new Label();
            dgvAuthors = new DataGridView();
            authorBindingSource = new BindingSource(components);
            btnAddAuthor = new Button();
            btnRemoveAuthor = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            authorIdColumn = new DataGridViewTextBoxColumn();
            authorNameColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAuthors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)authorBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 38);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 0;
            label1.Text = "Название:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 77);
            label2.Name = "label2";
            label2.Size = new Size(35, 15);
            label2.TabIndex = 1;
            label2.Text = "ISBN:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 119);
            label3.Name = "label3";
            label3.Size = new Size(76, 15);
            label3.TabIndex = 2;
            label3.Text = "Год издания:";
            // 
            // txtBookName
            // 
            txtBookName.Location = new Point(96, 30);
            txtBookName.Name = "txtBookName";
            txtBookName.Size = new Size(270, 23);
            txtBookName.TabIndex = 3;
            // 
            // txtIsbn
            // 
            txtIsbn.Location = new Point(96, 69);
            txtIsbn.Name = "txtIsbn";
            txtIsbn.Size = new Size(270, 23);
            txtIsbn.TabIndex = 4;
            // 
            // numYear
            // 
            numYear.Location = new Point(96, 111);
            numYear.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            numYear.Name = "numYear";
            numYear.Size = new Size(270, 23);
            numYear.TabIndex = 5;
            // 
            // chkAvailable
            // 
            chkAvailable.AutoSize = true;
            chkAvailable.Location = new Point(96, 153);
            chkAvailable.Name = "chkAvailable";
            chkAvailable.Size = new Size(84, 19);
            chkAvailable.TabIndex = 6;
            chkAvailable.Text = "В наличии";
            chkAvailable.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 224);
            label4.Name = "label4";
            label4.Size = new Size(87, 15);
            label4.TabIndex = 7;
            label4.Text = "Авторы книги:";
            // 
            // dgvAuthors
            // 
            dgvAuthors.AllowUserToAddRows = false;
            dgvAuthors.AutoGenerateColumns = false;
            dgvAuthors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAuthors.Columns.AddRange(new DataGridViewColumn[] { authorIdColumn, authorNameColumn });
            dgvAuthors.DataSource = authorBindingSource;
            dgvAuthors.Location = new Point(12, 242);
            dgvAuthors.MultiSelect = false;
            dgvAuthors.Name = "dgvAuthors";
            dgvAuthors.ReadOnly = true;
            dgvAuthors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAuthors.Size = new Size(251, 150);
            dgvAuthors.TabIndex = 8;
            // 
            // authorBindingSource
            // 
            authorBindingSource.DataSource = typeof(MyEF.Entities.Author);
            // 
            // btnAddAuthor
            // 
            btnAddAuthor.Location = new Point(269, 242);
            btnAddAuthor.Name = "btnAddAuthor";
            btnAddAuthor.Size = new Size(97, 68);
            btnAddAuthor.TabIndex = 9;
            btnAddAuthor.Text = "Добавить автора";
            btnAddAuthor.UseVisualStyleBackColor = true;
            btnAddAuthor.Click += btnAddAuthor_Click;
            // 
            // btnRemoveAuthor
            // 
            btnRemoveAuthor.Location = new Point(269, 316);
            btnRemoveAuthor.Name = "btnRemoveAuthor";
            btnRemoveAuthor.Size = new Size(97, 76);
            btnRemoveAuthor.TabIndex = 10;
            btnRemoveAuthor.Text = "Удалить автора";
            btnRemoveAuthor.UseVisualStyleBackColor = true;
            btnRemoveAuthor.Click += btnRemoveAuthor_Click;
            // 
            // btnSave
            // 
            btnSave.DialogResult = DialogResult.OK;
            btnSave.Location = new Point(12, 411);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(153, 46);
            btnSave.TabIndex = 11;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(221, 411);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(145, 46);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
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
            // FormBookEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(378, 478);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(btnRemoveAuthor);
            Controls.Add(btnAddAuthor);
            Controls.Add(dgvAuthors);
            Controls.Add(label4);
            Controls.Add(chkAvailable);
            Controls.Add(numYear);
            Controls.Add(txtIsbn);
            Controls.Add(txtBookName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormBookEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Редактирование книги";
            ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAuthors).EndInit();
            ((System.ComponentModel.ISupportInitialize)authorBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtBookName;
        private TextBox txtIsbn;
        private NumericUpDown numYear;
        private CheckBox chkAvailable;
        private Label label4;
        private DataGridView dgvAuthors;
        private BindingSource authorBindingSource;
        private Button btnAddAuthor;
        private Button btnRemoveAuthor;
        private Button btnSave;
        private Button btnCancel;
        private DataGridViewTextBoxColumn authorIdColumn;
        private DataGridViewTextBoxColumn authorNameColumn;
    }
}