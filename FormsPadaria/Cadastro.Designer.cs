namespace FormsPadaria
{
    partial class frmCadUsuario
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
            txtNome = new Label();
            txtEmail = new Label();
            label3 = new Label();
            label1 = new Label();
            comboBox1 = new ComboBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            btnCadUser = new Button();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.AutoSize = true;
            txtNome.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNome.ForeColor = SystemColors.ActiveCaptionText;
            txtNome.Location = new Point(73, 69);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(45, 17);
            txtNome.TabIndex = 0;
            txtNome.Text = "Nome";
            // 
            // txtEmail
            // 
            txtEmail.AutoSize = true;
            txtEmail.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = SystemColors.ActiveCaptionText;
            txtEmail.Location = new Point(73, 123);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(50, 17);
            txtEmail.TabIndex = 1;
            txtEmail.Text = "Email :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(73, 174);
            label3.Name = "label3";
            label3.Size = new Size(53, 17);
            label3.TabIndex = 2;
            label3.Text = "Senha :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(12, 225);
            label1.Name = "label1";
            label1.Size = new Size(114, 17);
            label1.TabIndex = 3;
            label1.Text = "Perfil de Acesso :\r\n";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(149, 225);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(153, 23);
            comboBox1.TabIndex = 4;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(149, 68);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(153, 23);
            textBox1.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(149, 117);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(153, 23);
            textBox2.TabIndex = 6;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(149, 168);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(153, 23);
            textBox3.TabIndex = 7;
            // 
            // btnCadUser
            // 
            btnCadUser.Location = new Point(190, 313);
            btnCadUser.Name = "btnCadUser";
            btnCadUser.Size = new Size(75, 23);
            btnCadUser.TabIndex = 8;
            btnCadUser.Text = "Cadastrar";
            btnCadUser.UseVisualStyleBackColor = true;
            // 
            // frmCadUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(387, 450);
            Controls.Add(btnCadUser);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(txtEmail);
            Controls.Add(txtNome);
            Name = "frmCadUsuario";
            Text = "Cadastro";
            Load += frmCadUsuario_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtNome;
        private Label txtEmail;
        private Label label3;
        private Label label1;
        private ComboBox comboBox1;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button btnCadUser;
    }
}