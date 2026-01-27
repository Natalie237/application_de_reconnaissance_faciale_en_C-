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
            txtPassword = new TextBox();
            btnTakePicture = new Button();
            picWebcam = new Emgu.CV.UI.ImageBox();
            btnEnregistrer = new Button();
            txtEmail = new TextBox();
            txtPrenom = new TextBox();
            txtNom = new TextBox();
            picPreview = new Emgu.CV.UI.ImageBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picWebcam).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(picPreview);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(btnTakePicture);
            panel1.Controls.Add(picWebcam);
            panel1.Controls.Add(btnEnregistrer);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(txtPrenom);
            panel1.Controls.Add(txtNom);
            panel1.Location = new Point(3, 8);
            panel1.Name = "panel1";
            panel1.Size = new Size(1465, 497);
            panel1.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(927, 277);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(285, 41);
            txtPassword.TabIndex = 7;
            // 
            // btnTakePicture
            // 
            btnTakePicture.Location = new Point(740, 433);
            btnTakePicture.Name = "btnTakePicture";
            btnTakePicture.Size = new Size(117, 47);
            btnTakePicture.TabIndex = 6;
            btnTakePicture.Text = "capturer";
            btnTakePicture.UseVisualStyleBackColor = true;
            btnTakePicture.Click += btnTakePicture_Click;
            // 
            // picWebcam
            // 
            picWebcam.Location = new Point(3, 4);
            picWebcam.Name = "picWebcam";
            picWebcam.Size = new Size(731, 490);
            picWebcam.TabIndex = 2;
            picWebcam.TabStop = false;
            // 
            // btnEnregistrer
            // 
            btnEnregistrer.Location = new Point(927, 371);
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.Size = new Size(193, 56);
            btnEnregistrer.TabIndex = 5;
            btnEnregistrer.Text = "S'inscrire";
            btnEnregistrer.UseVisualStyleBackColor = true;
            btnEnregistrer.Click += btnEnregistrer_Click_1;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(927, 199);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(285, 41);
            txtEmail.TabIndex = 3;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(927, 120);
            txtPrenom.Multiline = true;
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(285, 41);
            txtPrenom.TabIndex = 2;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(927, 44);
            txtNom.Multiline = true;
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(285, 41);
            txtNom.TabIndex = 1;
            // 
            // picPreview
            // 
            picPreview.Location = new Point(1250, 44);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(197, 187);
            picPreview.TabIndex = 2;
            picPreview.TabStop = false;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1471, 517);
            Controls.Add(panel1);
            Name = "Register";
            Text = "Register";
            Load += Register_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picWebcam).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtNom;
        private Button btnEnregistrer;
        private TextBox txtEmail;
        private TextBox txtPrenom;
        private Emgu.CV.UI.ImageBox picWebcam;
        private Button btnTakePicture;
        private TextBox txtPassword;
        private Emgu.CV.UI.ImageBox picPreview;
    }
}