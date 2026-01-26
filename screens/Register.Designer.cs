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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            btnTakePicture = new Button();
            picWebcam = new Emgu.CV.UI.ImageBox();
            btnEnregistrer = new Button();
            txtTel = new TextBox();
            txtEmail = new TextBox();
            txtPrenom = new TextBox();
            txtNom = new TextBox();
            txtPassword = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picWebcam).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(btnTakePicture);
            panel1.Controls.Add(picWebcam);
            panel1.Controls.Add(btnEnregistrer);
            panel1.Controls.Add(txtTel);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(txtPrenom);
            panel1.Controls.Add(txtNom);
            panel1.Location = new Point(3, 8);
            panel1.Name = "panel1";
            panel1.Size = new Size(794, 439);
            panel1.TabIndex = 0;
            // 
            // btnTakePicture
            // 
            btnTakePicture.Location = new Point(331, 389);
            btnTakePicture.Name = "btnTakePicture";
            btnTakePicture.Size = new Size(78, 29);
            btnTakePicture.TabIndex = 6;
            btnTakePicture.Text = "capturer";
            btnTakePicture.UseVisualStyleBackColor = true;
            // 
            // picWebcam
            // 
            picWebcam.Location = new Point(3, 4);
            picWebcam.Name = "picWebcam";
            picWebcam.Size = new Size(322, 414);
            picWebcam.TabIndex = 2;
            picWebcam.TabStop = false;
            // 
            // btnEnregistrer
            // 
            btnEnregistrer.Location = new Point(497, 362);
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.Size = new Size(193, 56);
            btnEnregistrer.TabIndex = 5;
            btnEnregistrer.Text = "S'inscrire";
            btnEnregistrer.UseVisualStyleBackColor = true;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(483, 217);
            txtTel.Multiline = true;
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(285, 41);
            txtTel.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(483, 154);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(285, 41);
            txtEmail.TabIndex = 3;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(483, 82);
            txtPrenom.Multiline = true;
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(285, 41);
            txtPrenom.TabIndex = 2;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(483, 25);
            txtNom.Multiline = true;
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(285, 41);
            txtNom.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(483, 291);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(285, 41);
            txtPassword.TabIndex = 7;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "Register";
            Text = "Register";
            Load += Register_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picWebcam).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtNom;
        private Button btnEnregistrer;
        private TextBox txtTel;
        private TextBox txtEmail;
        private TextBox txtPrenom;
        private Emgu.CV.UI.ImageBox picWebcam;
        private Button btnTakePicture;
        private TextBox txtPassword;
    }
}