using System;

using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace XPRock_Vault
{
    public partial class decryptpas : Form
    {
        public decryptpas()
        {
            InitializeComponent();
        }
        public string password="";
        private void decryptpas_Load(object sender, EventArgs e)
        {

        }

        private void OK_Click(object sender, EventArgs e)
        {
            password = textBox1.Text;
            if (password.Length == 16 || password.Length == 32)
            {
                this.Close();
            }
            else
            {
                MessageBox.Show("Password should be 16 or 32ch!!", "Windows CE system", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
            }
        }
    }
}