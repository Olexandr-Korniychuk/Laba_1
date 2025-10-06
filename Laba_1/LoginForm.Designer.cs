namespace Laba_1
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            Text = new Label();
            label2 = new Label();
            Login = new TextBox();
            Password = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(342, 298);
            button1.Name = "button1";
            button1.Size = new Size(130, 49);
            button1.TabIndex = 0;
            button1.Text = "Увійти";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(342, 366);
            button2.Name = "button2";
            button2.Size = new Size(130, 44);
            button2.TabIndex = 1;
            button2.Text = "Зареєструватися";
            button2.UseVisualStyleBackColor = true;
            // 
            // Text
            // 
            Text.AutoSize = true;
            Text.Location = new Point(290, 160);
            Text.Name = "Text";
            Text.Size = new Size(78, 15);
            Text.TabIndex = 2;
            Text.Text = "Введіть логін";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(290, 213);
            label2.Name = "label2";
            label2.Size = new Size(89, 15);
            label2.TabIndex = 3;
            label2.Text = "Введіть пароль";
            // 
            // Login
            // 
            Login.Location = new Point(490, 153);
            Login.Name = "Login";
            Login.Size = new Size(94, 23);
            Login.TabIndex = 4;
            // 
            // Password
            // 
            Password.Location = new Point(490, 205);
            Password.Name = "Password";
            Password.Size = new Size(94, 23);
            Password.TabIndex = 5;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Password);
            Controls.Add(Login);
            Controls.Add(label2);
            Controls.Add(Text);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Label Text;
        private Label label2;
        private TextBox Login;
        private TextBox Password;
    }
}
