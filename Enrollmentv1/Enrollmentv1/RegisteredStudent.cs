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
    public partial class RegisteredStudent : Form
    {
        private OleDbConnection conn = new OleDbConnection();
        private OleDbConnection connreg = new OleDbConnection();
        private object executivevalue;
        public RegisteredStudent(String pass_user)
        {
            InitializeComponent();
            conn.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + GlobalVariable.DB1Student;
            connreg.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + GlobalVariable.DB2Registerd;
            userid2.Text = pass_user;
            executivevalue = pass_user;
        }

        public void RegisteredStudent_Load(object sender, EventArgs e)
        {
            try
            {

                conn.Open();
                OleDbCommand cmd = new OleDbCommand();
                cmd.Connection = conn;

                cmd.CommandText = "SELECT * FROM StudentList where SID ='" + userid2.Text + "'";
                OleDbDataReader search = cmd.ExecuteReader();
                if (search.Read())
                {
                 //   search["SFN"].ToString();
                    String fn = search["SFN"].ToString();
                    String ln = search["SLN"].ToString();
                    sname.Text = fn + " " + ln;
                    sname2.Text = fn + ln;
                    String id = search["SID"].ToString();
                    sid.Text = id;
                    scourse.Text = search["SC"].ToString();
                    String y = search["SYEAR"].ToString();
                    yearnum.Text  = y;
                    String sem = search["SSEM"].ToString();
                    ssem.Text = sem;

                     if (y == "1")
                    {
                        syear.Text = y + "st" + " Year";
                        YearID.Text = y + "st";
                        
                    }
                    else if (y == "2")
                    {
                        syear.Text = y + "nd" + " Year";
                        YearID.Text = y + "nd";
                    }
                    else if (y == "3")
                    {
                        syear.Text = y + "rd" + " Year";
                        YearID.Text = y + "rd";
                    }
                    else if (y == "4" || y == "5")
                    {
                        syear.Text = y + "th" + " Year";
                        YearID.Text = y + "th";
                    }
                    if (sem == "1")
                    {
                        ssem3.Text = sem + "st";
                    }
                    else if (sem == "2")
                    {
                        ssem3.Text = sem + "nd";
                    }
                }
                //-----------Table Load--------------------
                connreg.Open();
                OleDbCommand cmd1 = new OleDbCommand();
                cmd1.Connection = connreg;
                cmd1.CommandText = "SELECT Subject_Code,Subject,Grade FROM "+ sname2.Text +" where SEMESTER = '"+ ssem3.Text +"' and YEARLEVEL = '"+ YearID.Text +"'";
                //---------------------------changeable^^^^^------------------------------------------------------
                OleDbDataAdapter extend = new OleDbDataAdapter(cmd1);
                DataTable tab = new DataTable();
                extend.Fill(tab);
                LOADTable.DataSource = tab;
                conn.Close();
                connreg.Close();
                //------------------- FAILED AND PASS!!--------------------
             /*   int pfsum = 0;
                int pftotal = 0;
                int i;
                for (i = 0 ; i < LOADTable.Rows.Count; ++i)
                {
                    pfsum += Convert.ToInt32(LOADTable.Rows[i].Cells[3].Value);
                }
                pftotal = pfsum / i;

                if (pftotal == 0)
                {
                    MessageBox.Show("Grades Not Encoded..Please Check Later..");
                    this.Close();
                    login back = new login();
                    back.ShowDialog();
                }
                if (pftotal > 75)
                {
                    pflabel.Text = "Your Passed!";
                    label3.Text = pftotal.ToString();
;
                    this.Connection.Visible = true;
                }
                else if (pftotal < 75)
                {
                    pflabel.Text = "Your Failed!";
                    label3.Text = pftotal.ToString();
                    this.Connection.Visible = false;
                }*/


            }
            catch (Exception ex)
            {
                //Status.Text = "NOT CONNECTED!";
                MessageBox.Show("ERROR! Kindly contact a Technician!!!                         " + ex);
            }
        
        }

        private void LogoutB_Click(object sender, EventArgs e)
        {
            this.Hide();
            login back = new login();
            back.ShowDialog();
            
        }

        private void SearchTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void LOADTable_SelectionChanged(object sender, EventArgs e)
        {
          /*  DataRowView _drv = (DataRowView)this.LOADTable.CurrentRow.DataBoundItem;
            DataRow _dr = _drv.Row;


            this.lblCode.Text = _dr[0].ToString();
            this.lblSubject.Text = _dr[1].ToString();
            this.lblUnits.Text = _dr[2].ToString();
            */
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void LOADTable_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void LOADTable_MouseCaptureChanged(object sender, EventArgs e)
        {
            
        }

        private void LOADTable_MouseMove(object sender, MouseEventArgs e)
        {
           
        }

        private void lblUnits_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int incre;
                int result = Convert.ToInt32(yearnum.Text);
                int ssem2 = Convert.ToInt32(ssem.Text);
                if (ssem2 == 1)
                {
                    incre = result;
                    int sem1 = ssem2 + 1;
                    conn.Open();
                    OleDbCommand cmd = new OleDbCommand();
                    cmd.Connection = conn;
                    cmd.CommandText = "UPDATE StudentList SET LINKING = null,SYEAR = '" + incre + "',SSEM = '" + sem1 + "' WHERE SID = '" + sid.Text + "'";
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                else
                {
                    incre = result + 1;
                    int sem1 = ssem2 - 1;
                    conn.Open();
                    OleDbCommand cmd = new OleDbCommand();
                    cmd.Connection = conn;
                    cmd.CommandText = "UPDATE StudentList SET LINKING = null,SYEAR = '" + incre + "',SSEM = '" + sem1 + "' WHERE SID = '" + sid.Text + "'";
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                this.Hide();
                Registration1 x = new Registration1(userid2.Text);
                x.ShowDialog();
            }
            catch (Exception ex)
            {
                //Status.Text = "NOT CONNECTED!";
                MessageBox.Show("ERROR! Kindly contact a Technician!!!                         " + ex);
            }
        
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

            conn.Open();
            OleDbCommand cmd = new OleDbCommand();
            cmd.Connection = conn;

            OleDbCommand cmd1 = new OleDbCommand();
            cmd1.Connection = connreg;

            cmd.CommandText = "SELECT * FROM StudentList where SID ='" + userid2.Text + "'";
            OleDbDataReader search = cmd.ExecuteReader();
            int convo = Convert.ToInt32(tbingrade.Text);
            if (convo >= 65 && convo < 100)
            {
                //----------------------------------------

                for (int counter = 0; counter < (LOADTable.Rows.Count); counter++)
                {

                    if (search.Read())
                    {
                        String id = search["SID"].ToString();
                        if (userid2.Text == id)
                        {
                            String fn = search["SFN"].ToString();
                            String ln = search["SLN"].ToString();
                            sname.Text = fn + ln;

                            connreg.Open();
                            cmd1.CommandText = "UPDATE " + sname.Text + " SET Grade = '" + tbingrade.Text + "' WHERE Subject = '" + subject.Text + "'";
                            cmd1.ExecuteNonQuery();

                            //-------------------RESET ALL COLUMNS-------------------
                            String sem = search["SSEM"].ToString();
                          //  ssem.Text = sem;

                            if (sem == "1")
                            {
                                ssem.Text = sem + "st";
                            }
                            else if (sem == "2")
                            {
                                ssem.Text = sem + "nd";
                            }

                            String yr = search["SYEAR"].ToString();
                         //   syear.Text = yr;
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
                            LOADTable.DataSource = tab;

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

        private void LOADTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow row = this.LOADTable.Rows[e.RowIndex];

                lblsubjectcode.Text = row.Cells[0].Value.ToString();
                subject.Text = row.Cells[1].Value.ToString();
            }
        }

        private void ssem3_Click(object sender, EventArgs e)
        {

        }

        private void gradenum_Click(object sender, EventArgs e)
        {

        }

        private void ssem_Click(object sender, EventArgs e)
        {

        }

        private void yearnum_Click(object sender, EventArgs e)
        {

        }

        private void YearID_Click(object sender, EventArgs e)
        {

        }

        private void sname2_Click(object sender, EventArgs e)
        {

        }

        private void userid2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                    conn.Open();
                    OleDbCommand cmd = new OleDbCommand();
                    cmd.Connection = conn;
                    cmd.CommandText = "UPDATE StudentList SET Approval = '" + sid.Text + "' WHERE SID = '" + sid.Text + "'";
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Wait Untill your dean bla bla bla");
                    this.Hide();
                    login x = new login();
                    x.ShowDialog();

            }
            catch (Exception ex)
            {
                //Status.Text = "NOT CONNECTED!";
                MessageBox.Show("ERROR! Kindly contact a Technician!!!                         " + ex);
            }
        }
    }
}
