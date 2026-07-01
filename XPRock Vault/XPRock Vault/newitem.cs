using System;

using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace XPRock_Vault
{
    public partial class newitem : Form
    {
        public newitem()
        {
            InitializeComponent();
        }
        
        public credential item;
        private void button1_Click(object sender, EventArgs e)
        {
            //add
            item = new credential();
            item.service = tbService.Text;
            item.user = tbUser.Text;
            item.password = tbpassword.Text;
            item.comment = tbcomment.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}