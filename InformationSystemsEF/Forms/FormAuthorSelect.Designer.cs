namespace InformationSystemsEF.Forms
{
    partial class FormAuthorSelect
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
            dgvAuthors = new DataGridView();
            authorIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            authorNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            authorBindingSource = new BindingSource(components);
            btnSelect = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAuthors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)authorBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dgvAuthors
            // 
            dgvAuthors.AutoGenerateColumns = false;
            dgvAuthors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAuthors.Columns.AddRange(new DataGridViewColumn[] { authorIdDataGridViewTextBoxColumn, authorNameDataGridViewTextBoxColumn });
            dgvAuthors.DataSource = authorBindingSource;
            dgvAuthors.Location = new Point(12, 12);
            dgvAuthors.MultiSelect = false;
            dgvAuthors.Name = "dgvAuthors";
            dgvAuthors.ReadOnly = true;
            dgvAuthors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAuthors.Size = new Size(257, 188);
            dgvAuthors.TabIndex = 0;
            // 
            // authorIdDataGridViewTextBoxColumn
            // 
            authorIdDataGridViewTextBoxColumn.DataPropertyName = "AuthorId";
            authorIdDataGridViewTextBoxColumn.HeaderText = "ID";
            authorIdDataGridViewTextBoxColumn.Name = "authorIdDataGridViewTextBoxColumn";
            authorIdDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // authorNameDataGridViewTextBoxColumn
            // 
            authorNameDataGridViewTextBoxColumn.DataPropertyName = "AuthorName";
            authorNameDataGridViewTextBoxColumn.HeaderText = "Имя автора";
            authorNameDataGridViewTextBoxColumn.Name = "authorNameDataGridViewTextBoxColumn";
            authorNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // authorBindingSource
            // 
            authorBindingSource.DataSource = typeof(MyEF.Entities.Author);
            // 
            // btnSelect
            // 
            btnSelect.DialogResult = DialogResult.OK;
            btnSelect.Location = new Point(275, 12);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(106, 59);
            btnSelect.TabIndex = 1;
            btnSelect.Text = "Выбрать";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(275, 77);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(106, 60);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormAuthorSelect
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(407, 243);
            Controls.Add(btnCancel);
            Controls.Add(btnSelect);
            Controls.Add(dgvAuthors);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "FormAuthorSelect";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Выбор автора";
            ((System.ComponentModel.ISupportInitialize)dgvAuthors).EndInit();
            ((System.ComponentModel.ISupportInitialize)authorBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvAuthors;
        private DataGridViewTextBoxColumn authorIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn authorNameDataGridViewTextBoxColumn;
        private BindingSource authorBindingSource;
        private Button btnSelect;
        private Button btnCancel;
    }
}