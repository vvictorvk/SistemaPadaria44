namespace FormsPadaria
{
    partial class Menu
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
            Usuário = new GroupBox();
            btnListar1 = new Button();
            btnAlterUsu = new Button();
            btnCadUso = new Button();
            Usuário.SuspendLayout();
            SuspendLayout();
            // 
            // Usuário
            // 
            Usuário.Controls.Add(btnListar1);
            Usuário.Controls.Add(btnAlterUsu);
            Usuário.Controls.Add(btnCadUso);
            Usuário.Location = new Point(12, 12);
            Usuário.Name = "Usuário";
            Usuário.Size = new Size(271, 95);
            Usuário.TabIndex = 0;
            Usuário.TabStop = false;
            Usuário.Text = "Usuário";
            // 
            // btnListar1
            // 
            btnListar1.Location = new Point(178, 42);
            btnListar1.Name = "btnListar1";
            btnListar1.Size = new Size(75, 23);
            btnListar1.TabIndex = 3;
            btnListar1.Text = "Listar";
            btnListar1.UseVisualStyleBackColor = true;
            // 
            // btnAlterUsu
            // 
            btnAlterUsu.Location = new Point(97, 42);
            btnAlterUsu.Name = "btnAlterUsu";
            btnAlterUsu.Size = new Size(75, 23);
            btnAlterUsu.TabIndex = 2;
            btnAlterUsu.Text = "Alterar";
            btnAlterUsu.UseVisualStyleBackColor = true;
            btnAlterUsu.Click += button1_Click;
            // 
            // btnCadUso
            // 
            btnCadUso.Location = new Point(16, 42);
            btnCadUso.Name = "btnCadUso";
            btnCadUso.Size = new Size(75, 23);
            btnCadUso.TabIndex = 1;
            btnCadUso.Text = "Cadastrar";
            btnCadUso.UseVisualStyleBackColor = true;
            btnCadUso.Click += btnCadUso_Click;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Usuário);
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Name = "Menu";
            Text = "Menu";
            Usuário.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox Usuário;
        private Button btnAlterUsu;
        private Button btnCadUso;
        private Button btnListar1;
    }
}