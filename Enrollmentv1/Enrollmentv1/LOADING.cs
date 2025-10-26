using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace Enrollmentv1
{
    public partial class LOADING : Form
    {
        String accessCon = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source =Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + GlobalVariable.DB1Student;
        public LOADING()
        {
            InitializeComponent();
        }

        private void LOADING_Load(object sender, EventArgs e)
        {

        }

        private void LOADING_Click(object sender, EventArgs e)
        {

        }

        private void LOADING_MouseCaptureChanged(object sender, EventArgs e)
        {

        }
        private void LOADING_InputLanguageChanged(object sender, InputLanguageChangedEventArgs e)
        {

        }

        private void LOADING_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void zonn_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                OleDbConnection con = new OleDbConnection(accessCon);
                con.Open();
                this.Hide();
                this.Close();
                login run = new login();
                run.ShowDialog();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex);
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Admin open = new Admin();
            open.ShowDialog();
            
        }
    }
}
    


