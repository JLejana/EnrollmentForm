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
    public partial class newnext : Form
    {
        private OleDbConnection conn = new OleDbConnection();

        public newnext()
        {
            InitializeComponent();
            conn.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|/enrollment.accdb";
                
        }

        private void button1_Click(object sender, EventArgs e)
        {
            conn.Open();
            OleDbCommand command = new OleDbCommand();
            command.Connection = conn;
            command.CommandText = "SELECT * FROM StudentList where SID ='" + StudentNum.Text + "' and SPASS='" + StudentPassword.Text + "'";
            OleDbDataReader search = command.ExecuteReader();
            int x = 0;
            while (search.Read())
            {
                x = x + 1;
            }
            if (x == 1)
            {
                MessageBox.Show("Verified. Going Back to Login Page");
                this.Hide();
                conn.Close();
                login x1 = new login();
                x1.ShowDialog();
            }
            else
            {
                MessageBox.Show("Incorrect!");
            }
            conn.Close();
        }

        private void newnext_Load(object sender, EventArgs e)
        {
          //  string txt = StudentNum.Text;
           // StudentNum.Text = "C" + Convert.ToInt32(txt.Substring(1, txt.Length - 1)) + 1;
            try
            {
                conn.Open();
                //--------------------------------

                OleDbCommand command = new OleDbCommand();
                command.Connection = conn;
                command.CommandText = "SELECT TOP 1 SID FROM StudentList ORDER BY ID DESC";
                OleDbDataReader reader = command.ExecuteReader();
                reader.Read();
                String x = reader["SID"].ToString();
                StudentNum.Text = x;
                OleDbCommand command1 = new OleDbCommand();
                command1.Connection = conn;
                command1.CommandText = "SELECT TOP 1 SC FROM StudentList ORDER BY ID DESC";
                OleDbDataReader reader1 = command1.ExecuteReader();
                reader1.Read();
                String x1 = reader1["SC"].ToString();
                scourse.Text = x1;
                //-------------------------------- 
                OleDbCommand command2 = new OleDbCommand();
                command2.Connection = conn;
                if (scourse.Text== "Bachelor of Industrial Engineering") {
                    command2.CommandText = "ALTER TABLE IE ADD COLUMN " + StudentNum.Text.Trim()+ " Text(250)";
                    command2.ExecuteNonQuery();
                }

                else if (scourse.Text == "Bachelor of Civil Engineering") {
                    command2.CommandText = "ALTER TABLE CE ADD COLUMN " + StudentNum.Text.Trim() + " Text(250)";
                    command2.ExecuteNonQuery();
                }
                //else if (scourse.Text == "Bachelor of Computer Engineering") {
                //    command2.CommandText = "ALTER TABLE CpE ADD COLUMN " + StudentNum.Text.Trim() + " Text(250)";
                //    command2.ExecuteNonQuery();
                //}
                
                //--------------------------------            
                Status1.Text = "CONNECTED!";
                conn.Close();
            }

            catch (Exception ex)
            {
                Status1.Text = "NOT CONNECTED!";
                MessageBox.Show("ERROR! Kindly contact a Technician!!!                         " + ex);
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
