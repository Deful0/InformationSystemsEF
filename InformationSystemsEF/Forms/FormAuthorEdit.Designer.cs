namespace InformationSystemsEF.Forms
{
    partial class FormAuthorEdit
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
            lblAuthorName = new Label();
            txtAuthorName = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblAuthorName
            // 
            lblAuthorName.AutoSize = true;
            lblAuthorName.Location = new Point(12, 25);
            lblAuthorName.Name = "lblAuthorName";
            lblAuthorName.Size = new Size(74, 15);
            lblAuthorName.TabIndex = 0;
            lblAuthorName.Text = "Имя автора:";
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(12, 43);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.Size = new Size(221, 23);
            txtAuthorName.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.DialogResult = DialogResult.OK;
            btnSave.Location = new Point(12, 97);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(98, 66);
            btnSave.TabIndex = 2;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(126, 97);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(107, 66);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormAuthorEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(252, 205);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtAuthorName);
            Controls.Add(lblAuthorName);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAuthorEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Редактирование автора";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAuthorName;
        private TextBox txtAuthorName;
        private Button btnSave;
        private Button btnCancel;
    }
}