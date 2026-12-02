namespace Assignment4._2._1
{
    partial class Form1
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
            UserIdTextBox = new TextBox();
            PasswordTextBox = new TextBox();
            LoginButton = new Button();
            userIdLabel = new Label();
            passwordLabel = new Label();
            SuspendLayout();
            // 
            // UserIdTextBox
            // 
            UserIdTextBox.Location = new Point(204, 222);
            UserIdTextBox.Margin = new Padding(6, 7, 6, 7);
            UserIdTextBox.Name = "UserIdTextBox";
            UserIdTextBox.Size = new Size(445, 43);
            UserIdTextBox.TabIndex = 2;
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Location = new Point(204, 333);
            PasswordTextBox.Margin = new Padding(6, 7, 6, 7);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.Size = new Size(445, 43);
            PasswordTextBox.TabIndex = 3;
            PasswordTextBox.UseSystemPasswordChar = true;
            // 
            // LoginButton
            // 
            LoginButton.Location = new Point(204, 444);
            LoginButton.Margin = new Padding(6, 7, 6, 7);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(450, 79);
            LoginButton.TabIndex = 4;
            LoginButton.Text = "Login";
            LoginButton.Click += LoginButton_Click;
            // 
            // userIdLabel
            // 
            userIdLabel.AutoSize = true;
            userIdLabel.Location = new Point(204, 173);
            userIdLabel.Margin = new Padding(6, 0, 6, 0);
            userIdLabel.Name = "userIdLabel";
            userIdLabel.Size = new Size(103, 37);
            userIdLabel.TabIndex = 0;
            userIdLabel.Text = "User ID";
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Location = new Point(204, 284);
            passwordLabel.Margin = new Padding(6, 0, 6, 0);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(128, 37);
            passwordLabel.TabIndex = 1;
            passwordLabel.Text = "Password";
            // 
            // Form1
            // 
            AcceptButton = LoginButton;
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(972, 921);
            Controls.Add(userIdLabel);
            Controls.Add(passwordLabel);
            Controls.Add(UserIdTextBox);
            Controls.Add(PasswordTextBox);
            Controls.Add(LoginButton);
            Margin = new Padding(6, 7, 6, 7);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Teacher Login";
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox UserIdTextBox;
        private TextBox PasswordTextBox;
        private Button LoginButton;

        #endregion

        private Label userIdLabel;
        private Label passwordLabel;
    }
}
