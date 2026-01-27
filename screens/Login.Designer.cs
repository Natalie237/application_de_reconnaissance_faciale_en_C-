namespace FaceDetector3._0.screens
{
    partial class Login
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
            lblStatut = new Label();
            picLogin = new Emgu.CV.UI.ImageBox();
            ((System.ComponentModel.ISupportInitialize)picLogin).BeginInit();
            SuspendLayout();
            // 
            // lblStatut
            // 
            lblStatut.AutoSize = true;
            lblStatut.Location = new Point(872, 136);
            lblStatut.Name = "lblStatut";
            lblStatut.Size = new Size(50, 20);
            lblStatut.TabIndex = 1;
            lblStatut.Text = "label1";
            // 
            // picLogin
            // 
            picLogin.Location = new Point(12, 12);
            picLogin.Name = "picLogin";
            picLogin.Size = new Size(506, 483);
            picLogin.TabIndex = 2;
            picLogin.TabStop = false;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1152, 507);
            Controls.Add(picLogin);
            Controls.Add(lblStatut);
            Name = "Login";
            Text = "Login";
            Load += Login_Load;
            ((System.ComponentModel.ISupportInitialize)picLogin).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblStatut;
        private Emgu.CV.UI.ImageBox picLogin;
    }
}