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
    public partial class Faculty : Form
    {
        String accessCon = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|/enrollment.accdb";

        public Faculty()
        {
            InitializeComponent();
        }

        private void Faculty_Load(object sender, EventArgs e)
        {
            try
            {

                // OleDbConnection conn = null;
                OleDbConnection conn = new OleDbConnection(accessCon);
                conn.Open();
                status.Text = "CONNECTED!";
                conn.Close();
            }

            catch (Exception ex)
            {
                status.Text = "NOT CONNECTED!";
                MessageBox.Show("ERROR! Kindly contact a Technician!!!                       " + ex);
            }
        }

        private void loginb_Click(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection(accessCon);
            conn.Open();
            OleDbCommand cmd1 = new OleDbCommand();
            cmd1.Connection = conn;
            cmd1.CommandText = "SELECT * FROM Main where username ='" + user.Text + "' and password='" + pass.Text + "'";
            OleDbDataReader search = cmd1.ExecuteReader();
            int x = 0;
            while (search.Read())
            {
                x = x + 1;
            }
            if (x == 1)
            {
             //   MessageBox.Show("Welcome!");
                this.Hide();
                Student_Faculty reg1 = new Student_Faculty();
                reg1.ShowDialog();
                conn.Close();
            }
            else
            {
                MessageBox.Show("Incorrect!");
            }
        }
    }
}
