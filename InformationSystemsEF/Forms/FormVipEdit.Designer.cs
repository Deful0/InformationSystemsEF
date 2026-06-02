namespace InformationSystemsEF.Forms
{
    partial class FormVipEdit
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
            lblCardNumber = new Label();
            lblDiscount = new Label();
            txtCardNumber = new TextBox();
            numDiscount = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numDiscount).BeginInit();
            SuspendLayout();
            // 
            // lblCardNumber
            // 
            lblCardNumber.AutoSize = true;
            lblCardNumber.Location = new Point(12, 29);
            lblCardNumber.Name = "lblCardNumber";
            lblCardNumber.Size = new Size(104, 15);
            lblCardNumber.TabIndex = 0;
            lblCardNumber.Text = "Номер VIP карты:\t";
            // 
            // lblDiscount
            // 
            lblDiscount.AutoSize = true;
            lblDiscount.Location = new Point(12, 78);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(70, 15);
            lblDiscount.TabIndex = 1;
            lblDiscount.Text = "Скидка (%):";
            // 
            // txtCardNumber
            // 
            txtCardNumber.Location = new Point(144, 21);
            txtCardNumber.Name = "txtCardNumber";
            txtCardNumber.Size = new Size(120, 23);
            txtCardNumber.TabIndex = 2;
            // 
            // numDiscount
            // 
            numDiscount.Location = new Point(144, 70);
            numDiscount.Name = "numDiscount";
            numDiscount.Size = new Size(120, 23);
            numDiscount.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(12, 110);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(104, 47);
            btnSave.TabIndex = 4;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(160, 110);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(104, 47);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormVipEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(282, 169);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(numDiscount);
            Controls.Add(txtCardNumber);
            Controls.Add(lblDiscount);
            Controls.Add(lblCardNumber);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormVipEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "VIP статус пользователя";
            ((System.ComponentModel.ISupportInitialize)numDiscount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCardNumber;
        private Label lblDiscount;
        private TextBox txtCardNumber;
        private NumericUpDown numDiscount;
        private Button btnSave;
        private Button btnCancel;
    }
}