namespace FaceDetector3._0.screens
{
    partial class Register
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
            panel1 = new Panel();
            picRegister = new PictureBox();
            txtNom = new TextBox();
            txtPrenom = new TextBox();
            txtEmail = new TextBox();
            txtTel = new TextBox();
            btnRegister = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picRegister).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnRegister);
            panel1.Controls.Add(txtTel);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(txtPrenom);
            panel1.Controls.Add(txtNom);
            panel1.Controls.Add(picRegister);
            panel1.Location = new Point(3, 8);
            panel1.Name = "panel1";
            panel1.Size = new Size(794, 439);
            panel1.TabIndex = 0;
            // 
            // picRegister
            // 
            picRegister.Location = new Point(3, 4);
            picRegister.Name = "picRegister";
            picRegister.Size = new Size(364, 264);
            picRegister.TabIndex = 0;
            picRegister.TabStop = false;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(413, 25);
            txtNom.Multiline = true;
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(355, 41);
            txtNom.TabIndex = 1;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(413, 111);
            txtPrenom.Multiline = true;
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(355, 41);
            txtPrenom.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(413, 197);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(355, 41);
            txtEmail.TabIndex = 3;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(413, 280);
            txtTel.Multiline = true;
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(355, 41);
            txtTel.TabIndex = 4;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(497, 362);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(193, 56);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "S'inscrire";
            btnRegister.UseVisualStyleBackColor = true;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "Register";
            Text = "Register";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picRegister).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtNom;
        private PictureBox picRegister;
        private Button btnRegister;
        private TextBox txtTel;
        private TextBox txtEmail;
        private TextBox txtPrenom;
    }
}