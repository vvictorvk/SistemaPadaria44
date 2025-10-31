namespace FormsPadaria
{
    partial class frmLogin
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

        private PictureBox GetPictureBox1()
        {
            return pictureBox;
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent(PictureBox pictureBox)
        {
            txtUser = new Label();
            txtSenha = new Label();
            btnLogin = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            pictureBox = new PictureBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // txtUser
            // 
            txtUser.AutoSize = true;
            txtUser.FlatStyle = FlatStyle.System;
            txtUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUser.Location = new Point(81, 157);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(63, 17);
            txtUser.TabIndex = 1;
            txtUser.Text = "Usuário :";
            txtUser.Click += label1_Click;
            // 
            // txtSenha
            // 
            txtSenha.AutoSize = true;
            txtSenha.FlatStyle = FlatStyle.System;
            txtSenha.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSenha.Location = new Point(91, 204);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(53, 17);
            txtSenha.TabIndex = 2;
            txtSenha.Text = "Senha :";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.ButtonHighlight;
            btnLogin.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(175, 265);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(94, 30);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "&Entrar";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(150, 156);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(155, 23);
            textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(150, 203);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.Size = new Size(155, 23);
            textBox2.TabIndex = 4;
            pictureBox.Image = FormsPadaria2.Properties.Resources.SENACpng;
            pictureBox.Location = new Point(138, 44);
            pictureBox.Name = "pictureBox1";
            pictureBox.Size = new Size(167, 85);
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox.TabIndex = 6;
            pictureBox.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ButtonHighlight;
            button1.ForeColor = Color.Red;
            button1.Location = new Point(191, 316);
            button1.Name = "button1";
            button1.Size = new Size(63, 23);
            button1.TabIndex = 6;
            button1.UseVisualStyleBackColor = false;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(485, 469);
            Controls.Add(button1);
            Controls.Add(pictureBox);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(btnLogin);
            Controls.Add(txtSenha);
            Controls.Add(txtUser);
            Name = "frmLogin";
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtUser;
        private Label txtSenha;
        private Button btnLogin;
        private TextBox textBox1;
        private TextBox textBox2;
        private PictureBox pictureBox1;
        private Button button1;
        private PictureBox pictureBox;
    }
}
