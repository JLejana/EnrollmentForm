using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enrollmentv1
{
    public partial class Admin : Form
    {
        string secondfile;
        string firstfile;
        public Admin()
        {
            InitializeComponent();
            GB1.Visible = false;
            bt2.Visible = false;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (aduser.Text == "1" && adpass.Text == "1")
            {
                GB1.Visible = true;
            }
        }

        private void btpath_Click(object sender, EventArgs e)
        {
           OpenFileDialog open = new OpenFileDialog();
           open.Filter = "Student Database|*Student.accdb|All files (*.*)|*.*";

            if (open.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                firstfile = open.SafeFileName;

                if (firstfile.ToString() == "Student.accdb")
                {
                    string pathfile = open.FileName;
                    GlobalVariable.DB1Student = pathfile;
                    confile1.Text = "CONNECTED";
                    bt2.Visible = true;
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Admin_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Registered Database|*Registered.accdb|All files (*.*)|*.*";

            if (open.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                secondfile = open.SafeFileName;

                if (secondfile.ToString() == "Registered.accdb")
                {
                    string pathfile = open.FileName;
                    GlobalVariable.DB2Registerd = pathfile;
                    confile2.Text = "CONNECTED";
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (confile1.Text == confile2.Text)
            {
                this.Hide();
                this.Close();
                LOADING run = new LOADING();
                run.ShowDialog();
            }
        }
    }
}
