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
    public partial class Student_Faculty : Form
    {
        private OleDbConnection conn = new OleDbConnection();
        private OleDbConnection connreg = new OleDbConnection();
      //  private object executivevalue;
        public Student_Faculty()
        {
            InitializeComponent();
            conn.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|/enrollment.accdb";
            connreg.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|/Registered.accdb";
         //   userid.Text = pass_user;
        //    executivevalue = pass_user;

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            try
            {

                conn.Open();
                OleDbCommand cmd = new OleDbCommand();
                cmd.Connection = conn;

                cmd.CommandText = "SELECT * FROM StudentList where SID ='" + tbidfind.Text + "'";
                OleDbDataReader search = cmd.ExecuteReader();
                if (search.Read())
                {
                    String id = search["SID"].ToString();
                    if (tbidfind.Text == id)
                    {
                        String fn = search["SFN"].ToString();
                        String ln = search["SLN"].ToString();
                        sname.Text = fn + ln;
                        snamev1.Text = "( " + fn + " " + ln +" )";
                        String sem = search["SSEM"].ToString();
                        ssem.Text = sem;

                        if (sem == "1")
                        {
                            ssem.Text = sem + "st";
                        }
                        else if (sem == "2")
                        {
                           ssem.Text = sem + "nd";
                        }

                        String yr = search["SYEAR"].ToString();
                        syear.Text = yr ;
                        if (yr == "1")
                        {
                            syear.Text = yr + "st";
                        }
                        else if (yr == "2")
                        {
                            syear.Text = yr + "nd";
                        }
                        else if (yr == "3")
                        {
                            syear.Text = yr + "rd";
                        }
                        else if (yr == "4" || yr == "5")
                        {
                            syear.Text = yr + "th";
                        }



                                OleDbCommand cmd1 = new OleDbCommand();
                                cmd1.Connection = connreg;
                                cmd1.CommandText = "SELECT Subject_Code,Subject,Grade FROM "+ sname.Text +" where YearLevel = '"+ syear.Text  +"' and Semester = '"+ ssem.Text +"'";
                                OleDbDataAdapter extend = new OleDbDataAdapter(cmd1);
                                DataTable tab = new DataTable();
                                extend.Fill(tab);
                                dgvsubject.DataSource = tab;
                                //CE();

                    }
                }
                else
                {
                    MessageBox.Show("Student ID Does not Exist");
                }
                conn.Close();
            }

            catch (Exception ex)
            {
           //     Status.Text = "NOT CONNECTED!";
                MessageBox.Show("ERROR! Kindly contact a Technician!!!                         " + ex);
            }
        }

        private void dgvsubject_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow row = this.dgvsubject.Rows[e.RowIndex];

                lblsubjectcode.Text = row.Cells[0].Value.ToString();
                lblsubject.Text = row.Cells[1].Value.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
  
            conn.Open();
            OleDbCommand cmd = new OleDbCommand();
            cmd.Connection = conn;

            OleDbCommand cmd1 = new OleDbCommand();
            cmd1.Connection = connreg;

            cmd.CommandText = "SELECT * FROM StudentList where SID ='" + tbidfind.Text + "'";
            OleDbDataReader search = cmd.ExecuteReader();
            int convo = Convert.ToInt32(tbgrade.Text);
            if (convo >= 65 && convo < 100)
            {
                //----------------------------------------

                for (int counter = 0; counter < (dgvsubject.Rows.Count); counter++)
                {

                    if (search.Read())
                    {
                        String id = search["SID"].ToString();
                        if (tbidfind.Text == id)
                        {
                            String fn = search["SFN"].ToString();
                            String ln = search["SLN"].ToString();
                            sname.Text = fn + ln;

                            connreg.Open();
                            cmd1.CommandText = "UPDATE " + sname.Text + " SET Grade = '" + tbgrade.Text + "' WHERE Subject = '" + lblsubject.Text + "'";
                            cmd1.ExecuteNonQuery();

                            //-------------------RESET ALL COLUMNS-------------------
                            String sem = search["SSEM"].ToString();
                            ssem.Text = sem;

                            if (sem == "1")
                            {
                                ssem.Text = sem + "st";
                            }
                            else if (sem == "2")
                            {
                                ssem.Text = sem + "nd";
                            }

                            String yr = search["SYEAR"].ToString();
                            syear.Text = yr;
                            if (yr == "1")
                            {
                                syear.Text = yr + "st";
                            }
                            else if (yr == "2")
                            {
                                syear.Text = yr + "nd";
                            }
                            else if (yr == "3")
                            {
                                syear.Text = yr + "rd";
                            }
                            else if (yr == "4" || yr == "5")
                            {
                                syear.Text = yr + "th";
                            }

                            cmd1.CommandText = "SELECT Subject_Code,Subject,Grade FROM " + sname.Text + " where YearLevel = '" + syear.Text + "' and Semester = '" + ssem.Text + "'";
                            OleDbDataAdapter extend = new OleDbDataAdapter(cmd1);
                            DataTable tab = new DataTable();
                            extend.Fill(tab);
                            dgvsubject.DataSource = tab;

                            //---------------------------------------------------------
                        }
                    }

                }
            }
            else
            {
                MessageBox.Show("Try Again");
            }
                connreg.Close();
                conn.Close();

        }

        private void tbgrade_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvsubject_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Student_Faculty_Load(object sender, EventArgs e)
        {
            try
            {

                conn.Open();
                OleDbCommand cmd = new OleDbCommand();
                cmd.Connection = conn;

                cmd.CommandText = "SELECT SID,SFN,SLN FROM Studentlist";
                OleDbDataAdapter extend = new OleDbDataAdapter(cmd);
                DataTable tab = new DataTable();
                extend.Fill(tab);
                studentlist.DataSource = tab;
                conn.Close();
            }
            catch (Exception ex)
            {
              //  Status.Text = "NOT CONNECTED!";
                MessageBox.Show("ERROR! Kindly contact a Technician!!!                         " + ex);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            login back = new login();
            back.ShowDialog();
        }

        private void studentlist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow row = this.studentlist.Rows[e.RowIndex];

                tbidfind.Text = row.Cells[0].Value.ToString();
            }
        }
    }
}
