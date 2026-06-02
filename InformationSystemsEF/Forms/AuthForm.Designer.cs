namespace InformationSystemsEF.Forms
{
    partial class AuthForm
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
            label1 = new Label();
            label2 = new Label();
            tb_login = new TextBox();
            tb_pass = new TextBox();
            button1 = new Button();
            lb_error = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 76);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 0;
            label1.Text = "Пароль";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 42);
            label2.Name = "label2";
            label2.Size = new Size(41, 15);
            label2.TabIndex = 1;
            label2.Text = "Логин";
            // 
            // tb_login
            // 
            tb_login.Location = new Point(113, 34);
            tb_login.Name = "tb_login";
            tb_login.Size = new Size(177, 23);
            tb_login.TabIndex = 2;
            // 
            // tb_pass
            // 
            tb_pass.Location = new Point(113, 68);
            tb_pass.Name = "tb_pass";
            tb_pass.PasswordChar = '*';
            tb_pass.Size = new Size(177, 23);
            tb_pass.TabIndex = 3;
            tb_pass.UseSystemPasswordChar = true;
            // 
            // button1
            // 
            button1.Location = new Point(34, 115);
            button1.Name = "button1";
            button1.Size = new Size(256, 47);
            button1.TabIndex = 4;
            button1.Text = "Вход";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lb_error
            // 
            lb_error.AutoSize = true;
            lb_error.Location = new Point(34, 186);
            lb_error.Name = "lb_error";
            lb_error.Size = new Size(0, 15);
            lb_error.TabIndex = 5;
            // 
            // AuthForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(308, 210);
            Controls.Add(lb_error);
            Controls.Add(button1);
            Controls.Add(tb_pass);
            Controls.Add(tb_login);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AuthForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Аутентификация";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox tb_login;
        private TextBox tb_pass;
        private Button button1;
        private Label lb_error;
    }
}