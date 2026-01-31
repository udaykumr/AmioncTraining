namespace win1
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
            passwordTxt = new Label();
            usernameTxt = new Label();
            userTxtbox = new TextBox();
            passwordTxtbox = new TextBox();
            loginBtn = new Button();
            SuspendLayout();
            // 
            // passwordTxt
            // 
            passwordTxt.AutoSize = true;
            passwordTxt.Location = new Point(139, 225);
            passwordTxt.Name = "passwordTxt";
            passwordTxt.Size = new Size(72, 20);
            passwordTxt.TabIndex = 3;
            passwordTxt.Text = "password";
            // 
            // usernameTxt
            // 
            usernameTxt.AutoSize = true;
            usernameTxt.Location = new Point(139, 180);
            usernameTxt.Name = "usernameTxt";
            usernameTxt.Size = new Size(77, 20);
            usernameTxt.TabIndex = 3;
            usernameTxt.Text = "user name";
            // 
            // userTxtbox
            // 
            userTxtbox.Location = new Point(215, 180);
            userTxtbox.Margin = new Padding(3, 4, 3, 4);
            userTxtbox.Name = "userTxtbox";
            userTxtbox.Size = new Size(114, 27);
            userTxtbox.TabIndex = 1;
            userTxtbox.TextChanged += userTxtbox_TextChanged;
            // 
            // passwordTxtbox
            // 
            passwordTxtbox.Location = new Point(215, 225);
            passwordTxtbox.Margin = new Padding(3, 4, 3, 4);
            passwordTxtbox.Name = "passwordTxtbox";
            passwordTxtbox.PasswordChar = '*';
            passwordTxtbox.Size = new Size(114, 27);
            passwordTxtbox.TabIndex = 1;
            // 
            // loginBtn
            // 
            loginBtn.Location = new Point(139, 297);
            loginBtn.Margin = new Padding(3, 4, 3, 4);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(86, 31);
            loginBtn.TabIndex = 2;
            loginBtn.Text = "login";
            loginBtn.UseVisualStyleBackColor = true;
            loginBtn.Click += save_btn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(usernameTxt);
            Controls.Add(passwordTxt);
            Controls.Add(loginBtn);
            Controls.Add(passwordTxtbox);
            Controls.Add(userTxtbox);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = " ";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label passwordTxt;
        private Label usernameTxt;
        private TextBox userTxtbox;
        private TextBox passwordTxtbox;
        private Button loginBtn;
    }
}
