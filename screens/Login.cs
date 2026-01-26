using Emgu.CV;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FaceDetector3._0.screens
{
    public partial class Login : Form
    {
        CascadeClassifier faceDetected;
        public Login()
        {
            InitializeComponent();
            faceDetected = new CascadeClassifier();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
