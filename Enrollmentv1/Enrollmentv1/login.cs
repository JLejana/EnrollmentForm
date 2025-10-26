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
    public partial class login : Form
    {
        String accessCon = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source =Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + GlobalVariable.DB1Student;
        public login()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void login_Load(object sender, EventArgs e)
        {
                try
                {
                    OleDbConnection conn = new OleDbConnection(accessCon);
                    conn.Open();
                    status.Text = "CONNECTED!";
                    conn.Close();
                }
                catch (OleDbException)
                {
                    MessageBox.Show("No Connection! Please Check Your Connection");
                }

                catch (Exception ex)
                {
                    MessageBox.Show("ERROR! Kindly contact a Technician!!!                       " + ex.GetType().ToString());
                }
            
        }

        private void loginb_Click(object sender, EventArgs e)
        {
                //-------------------1 connection-----------------------------
                OleDbConnection conn = new OleDbConnection(accessCon);
                conn.Open();
                OleDbCommand cmd1 = new OleDbCommand();
                cmd1.Connection = conn;
                cmd1.CommandText = "SELECT * FROM StudentList where SID ='" + user.Text + "' and SPASS='" + pass.Text + "'";
                OleDbDataReader search = cmd1.ExecuteReader();
                int x = 0;
                if (search.Read())
                {
                    x = x + 1;
                    String fn = search["SID"].ToString();
                    String ln = search["LINKING"].ToString();
                    String approve = search["Approval"].ToString();
                    String final = search["APPROVALIZE"].ToString();
                    if (fn == final)
                    {
                        MessageBox.Show("Connected!");
                    }
                    else if (ln == approve)
                    {
                        Warning.Text = "On Process Just wait";
                    }

                    else if (fn == ln)
                    {
                        this.Hide();
                        RegisteredStudent newreg1 = new RegisteredStudent(user.Text);
                        newreg1.ShowDialog();
                        conn.Close();
                    }

                    else if (x == 1)
                    {
                        // MessageBox.Show("Welcome New Student!");
                        this.Hide();
                        Registration1 reg1 = new Registration1(user.Text);
                        reg1.ShowDialog();
                        conn.Close();
                    }

                    else
                    {
                        Warning.Text = "User does not exist";
                    }
                }
            
        }

        private void label4_Click(object sender, EventArgs e)
        {
            this.Hide();
            @new x1 = new @new();
            x1.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void faculty1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Faculty open = new Faculty();
            open.ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
