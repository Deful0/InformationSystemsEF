namespace InformationSystemsEF.Forms
{
    partial class FormVipUsers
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
            dgvVipUsers = new DataGridView();
            userIdColumn = new DataGridViewTextBoxColumn();
            userVipCardColumn = new DataGridViewTextBoxColumn();
            discountColumn = new DataGridViewTextBoxColumn();
            vipUserBindingSource = new BindingSource(components);
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnBack = new Button();
            lblUserInfo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvVipUsers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)vipUserBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(103, 15);
            label1.TabIndex = 0;
            label1.Text = "VIP пользователи";
            // 
            // dgvVipUsers
            // 
            dgvVipUsers.AllowUserToAddRows = false;
            dgvVipUsers.AutoGenerateColumns = false;
            dgvVipUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVipUsers.Columns.AddRange(new DataGridViewColumn[] { userIdColumn, userVipCardColumn, discountColumn });
            dgvVipUsers.DataSource = vipUserBindingSource;
            dgvVipUsers.Location = new Point(12, 27);
            dgvVipUsers.MultiSelect = false;
            dgvVipUsers.Name = "dgvVipUsers";
            dgvVipUsers.ReadOnly = true;
            dgvVipUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVipUsers.Size = new Size(398, 226);
            dgvVipUsers.TabIndex = 1;
            // 
            // userIdColumn
            // 
            userIdColumn.DataPropertyName = "UserId";
            userIdColumn.HeaderText = "ID пользователя";
            userIdColumn.Name = "userIdColumn";
            userIdColumn.ReadOnly = true;
            // 
            // userVipCardColumn
            // 
            userVipCardColumn.DataPropertyName = "VipCardNumber";
            userVipCardColumn.HeaderText = "Номер карты";
            userVipCardColumn.Name = "userVipCardColumn";
            userVipCardColumn.ReadOnly = true;
            // 
            // discountColumn
            // 
            discountColumn.DataPropertyName = "DiscountPercent";
            discountColumn.HeaderText = "Скидка (%)";
            discountColumn.Name = "discountColumn";
            discountColumn.ReadOnly = true;
            // 
            // vipUserBindingSource
            // 
            vipUserBindingSource.DataSource = typeof(MyEF.Entities.VipUser);
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(416, 27);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(97, 52);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Добавить VIP";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(416, 85);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(97, 52);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(416, 143);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(97, 52);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Снять VIP";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(416, 201);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(97, 52);
            btnBack.TabIndex = 5;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // lblUserInfo
            // 
            lblUserInfo.AutoSize = true;
            lblUserInfo.Location = new Point(354, 9);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(159, 15);
            lblUserInfo.TabIndex = 6;
            lblUserInfo.Text = "Выберите VIP пользователя";
            // 
            // FormVipUsers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(525, 268);
            Controls.Add(lblUserInfo);
            Controls.Add(btnBack);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(dgvVipUsers);
            Controls.Add(label1);
            Name = "FormVipUsers";
            StartPosition = FormStartPosition.CenterParent;
            Text = "VIP пользователи";
            ((System.ComponentModel.ISupportInitialize)dgvVipUsers).EndInit();
            ((System.ComponentModel.ISupportInitialize)vipUserBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvVipUsers;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnBack;
        private Label lblUserInfo;
        private BindingSource vipUserBindingSource;
        private DataGridViewTextBoxColumn userIdColumn;
        private DataGridViewTextBoxColumn userVipCardColumn;
        private DataGridViewTextBoxColumn discountColumn;
    }
}