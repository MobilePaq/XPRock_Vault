using System;

using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
namespace XPRock_Vault
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private List<credential> list=new List<credential>();
        string appPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().GetModules()[0].FullyQualifiedName);
        private void Form1_Load(object sender, EventArgs e)
        {
            //MessageBox.Show(appPath);
            //parse the file...
            load();
            refrash();
            //list to listview
           
            //6treeView1.Nodes.
        }
        private void load() {
            if(!File.Exists(appPath+"\\data.xpr")) return;
            decryptpas dial = new decryptpas();
            dial.ShowDialog();
            byte[] key = Encoding.ASCII.GetBytes(dial.password);
            // key = dial.password
            byte[] alldata;
            using (FileStream fs = File.OpenRead(appPath + "\\data.xpr"))
            {
                alldata = new byte[fs.Length];
                fs.Read(alldata, 0, alldata.Length);
            }
            using (MemoryStream ms = new MemoryStream(Decrypt(alldata, key, Encoding.ASCII.GetBytes("coolapp771829239"))))
            using (StreamReader reader = new StreamReader(ms, Encoding.UTF8))
            {
                //string fileText = reader.ReadToEnd();
                while (!reader.EndOfStream) {
                    string line = reader.ReadLine();
                    Debug.WriteLine(line);
                    string[] data = line.Split('¦');
                    credential c = new credential();
                    c.service = data[0];
                    c.user = data[1];
                    c.password = data[2];
                    c.comment = data[3];
                    list.Add(c);
                }
            }

        }
        private void save() {
            decryptpas dial = new decryptpas();
            dial.ShowDialog();
            byte[] key = Encoding.ASCII.GetBytes(dial.password);
            StreamWriter sw = new StreamWriter(appPath + "\\data.xpr", false);
            string alldata="";
            foreach (credential c in list) {
                alldata+=c.service + '¦' + c.user + '¦' + c.password + '¦' + c.comment+'\n';
            }
            byte[] Encr = Encrypt(Encoding.UTF8.GetBytes(alldata), key, Encoding.ASCII.GetBytes("coolapp771829239"));
            sw.BaseStream.Write(Encr,0,Encr.Length);
            sw.Flush();
            sw.Close();
        }
        private void refrash() {
            treeView1.BeginUpdate();
            treeView1.Nodes.Clear();
            foreach (credential c in list)
            {
                TreeNode cr1 = new TreeNode(c.service);
                cr1.Nodes.Add("User:"+c.user);
                cr1.Nodes.Add("PW:" + c.password);
                cr1.Nodes.Add("Comment:" + c.comment);
                treeView1.Nodes.Add(cr1);
            }
            treeView1.EndUpdate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            newitem nid = new newitem();
            nid.ShowDialog();
            if (nid.DialogResult == DialogResult.OK) {
                list.Add(nid.item);
                refrash();
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode == null) return;
            if (treeView1.SelectedNode.Parent != null)
            {
                MessageBox.Show("Select the SERVICE name node, not username/password/comment!!");
                return;
            }
            string Delete = treeView1.SelectedNode.Text;
            credential itemToRemove = list.Find(c => c.service==Delete);

            if (itemToRemove != null)
            {
                list.Remove(itemToRemove);
                refrash();
            }
            else
            {
                MessageBox.Show("???", "???", MessageBoxButtons.OK, MessageBoxIcon.Exclamation,MessageBoxDefaultButton.Button1);
            }
        }
        public static byte[] Encrypt(byte[] data, byte[] key, byte[] iv)
        {
            using (RijndaelManaged rm = new RijndaelManaged())
            {
                rm.Key = key;
                rm.IV = iv;
                rm.Mode = CipherMode.CBC; // Стандарт для AES/Rijndael
                rm.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform encryptor = rm.CreateEncryptor())
                {
                    return encryptor.TransformFinalBlock(data, 0, data.Length);
                }
            }
        }

        public static byte[] Decrypt(byte[] data, byte[] key, byte[] iv)
        {
            using (RijndaelManaged rm = new RijndaelManaged())
            {
                rm.Key = key;
                rm.IV = iv;
                rm.Mode = CipherMode.CBC;
                rm.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform decryptor = rm.CreateDecryptor())
                {
                    return decryptor.TransformFinalBlock(data, 0, data.Length);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            save();
        }
    }
}