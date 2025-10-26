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

    public partial class @new : Form
    {
//String accessCon = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:/Users/Camille/Desktop/perpsthesis/enrollment.accdb";

        private OleDbConnection conn = new OleDbConnection();
        private string userpass;
        public @new()
        {
            InitializeComponent();
            conn.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + GlobalVariable.DB1Student;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox31_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                // ------------------------------------
               
                //-------------------------------------------------------
                OleDbCommand cmd = new OleDbCommand();
                cmd.Connection = conn;

                
                cmd.CommandText = "insert into StudentList (SFN,SMN,SLN,DATE_F,SN,SHA,SCN,SEM,SID,SPASS,SH,SR,SZC,SC,SG,EFN,EMN,ELN,EN,EHA,ECN,EEM,ERS,EG,ER,FFN,FMN,FLN,FCN,FN,FR,FHA,MFN,MMN,MLN,MCN,MN,MR,MHA)values('" +
                        sfn.Text + "','" + 
                        smn.Text + "','" +
                        sln.Text + "','" +
                        datea1.Value.ToString() + "','" +
                        sn.Text + "','" + 
                        sha.Text + "','" + 
                        scn.Text + "','" + 
                        sem.Text + "','" +
                        studentID.Text + "','" +
                        studentPass.Text + "','" +
                        sh.Text + "','" +
                        sr.Text + "','" +
                        szc.Text +  "','" + 
                        sc.Text + "','" +
                        sg.Text + "','" +
                         efn.Text + "','" +
                         eln.Text + "','" +
                         emn.Text + "','" +
                         en.Text + "','" +
                         eha.Text + "','" +
                         ecn.Text + "','" +
                         eem.Text + "','" +
                         ers.Text + "','" +
                         eg.Text + "','" +
                         er.Text + "','" +
                          ffn.Text + "','" + fmn.Text + "','" + fln.Text + "','" + fcn.Text + "','" + fn.Text + "','" + fr.Text + "','" + fha.Text + "','" +
                             mfn.Text + "','" + mmn.Text + "','" + mln.Text + "','" + mcn.Text + "','" + mn.Text + "','" + mr.Text + "','" + mha.Text +
                                 "')";

                cmd.ExecuteNonQuery();                             
                       MessageBox.Show("Registered! Username generate: " + userpass);
                       //---------------------TABLE REGISTERD!!!--------------------------------
                       OleDbConnection connreg = new OleDbConnection();
                       connreg.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + GlobalVariable.DB2Registerd;
                       connreg.Open();
                       OleDbCommand cmmd = new OleDbCommand("", connreg);
                       string test = sfn.Text + sln.Text;
                       cmmd.CommandText = "CREATE TABLE " + test + "([Student_ID] Text,[Subject_Code] Text,[Subject] Text,[Units] Text,[YearLevel] Text,[Semester] Text,[Grade] Number Default 0)";
                       if (connreg.State == ConnectionState.Open)
                       {
                           try
                           {
                               cmmd.ExecuteNonQuery();
                             //  MessageBox.Show("Add!");
                               connreg.Close();
                           }
                           catch (OleDbException expe)
                           {
                               MessageBox.Show(expe.Message);
                               connreg.Close();
                           }
                       }
                       else
                       {
                           MessageBox.Show("Error!");
                       }
                       //---------------------------------------
                this.Hide();
                login x1 = new login();
                x1.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error!                         " + ex);
            }

        }


        private void button2_Click(object sender, EventArgs e)
        {
             this.Hide();
             login x1 = new login();
             x1.ShowDialog();
        }

        private void new_Load(object sender, EventArgs e)
        {
           
            try
            {

                conn.Open();
                //-------------------------------------------------
                OleDbCommand command = new OleDbCommand();
                command.Connection = conn;
                command.CommandText = "SELECT TOP 1 ID FROM StudentList ORDER BY ID DESC";
                OleDbDataReader reader = command.ExecuteReader();
                reader.Read();
                String x = reader["ID"].ToString();
                int convX = Convert.ToInt32(x);
                int combX = convX + 1;
                String fxpass = Convert.ToString(combX);
               
           //     int[] letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
                Random rnum = new Random();
                int y = rnum.Next(1000, 9000);
            //    String y = letters[rnum.Next(0, 25)].ToString();
                
              //  char[] letters1 = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
                Random rnum1 = new Random();
                int y1 = rnum1.Next(100, 900);
           //     String y1 = letters[rnum1.Next(0, 25)].ToString();

                userpass = "15-" + y + "-" + y1;
           //   userpass = "P" + y + y1 + fxpass;
                studentID.Text = userpass;
                //-------------------------------------------------
                status1.Text = "CONNECTED!";
                conn.Close();
            }

            catch (Exception ex)
            {
                status1.Text = "NOT CONNECTED!";
                MessageBox.Show("ERROR! Kindly contact a Technician!!!                         " + ex);
            }
        }
        private void datea1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void studentPass_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            studentPass.PasswordChar = (checkBox1.Checked ? char.MinValue : '●');
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }
    }
}
