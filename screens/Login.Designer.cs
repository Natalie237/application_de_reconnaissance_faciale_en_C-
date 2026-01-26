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
            photoRec = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)photoRec).BeginInit();
            SuspendLayout();
            // 
            // photoRec
            // 
            photoRec.Location = new Point(3, 4);
            photoRec.Name = "photoRec";
            photoRec.Size = new Size(620, 497);
            photoRec.TabIndex = 0;
            photoRec.TabStop = false;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(863, 507);
            Controls.Add(photoRec);
            Name = "Login";
            Text = "Login";
            Load += Login_Load;
            ((System.ComponentModel.ISupportInitialize)photoRec).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox photoRec;
    }
}