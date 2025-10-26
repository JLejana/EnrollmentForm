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
    
    public partial class Registration1 : Form
    {

        
        private OleDbConnection conn = new OleDbConnection();
        private OleDbConnection connreg = new OleDbConnection();
        private object executivevalue;
        public Registration1(String pass_user)
        {
            InitializeComponent();
            conn.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + GlobalVariable.DB1Student;
            connreg.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + GlobalVariable.DB2Registerd;
            userid.Text = pass_user;
            executivevalue = pass_user;
        }
       
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Registration1_Load(object sender, EventArgs e)
        {
            try
            {

                conn.Open();
                OleDbCommand cmd = new OleDbCommand();
                cmd.Connection = conn;

                cmd.CommandText = "SELECT * FROM StudentList where SID ='" + userid.Text + "'";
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
                    scoursea.Text = search["SC"].ToString();
                    String y = search["SYEAR"].ToString();
                    String s = search["SSEM"].ToString();
                  //----------- YEAR ----------------
                    if (y == "1")
                    {
                        syear.Text = y + "st" + " Year";
                    }
                    else if (y == "2")
                    {
                        syear.Text = y + "nd" + " Year";
                    }
                    else if (y == "3")
                    {
                        syear.Text = y + "rd" + " Year";
                    }
                    else if (y == "4" || y == "5")
                    {
                        syear.Text = y + "th" + " Year";
                    }
                //----------------SEM---------------
                    if(s == "1")
                    {
                        ssem.Text = s + "st";
                    }
                    else if (s == "2")
                    {
                        ssem.Text = s + "nd";
                    }
                }

                //------
                if (scourse.Text == "Bachelor of Civil Engineering")
                {
                    OleDbCommand cmd1 = new OleDbCommand();
                    cmd1.Connection = conn;
                    cmd1.CommandText = "SELECT YearLevel,SubjectCode,SubjectTitle,TotalUnits FROM CE";
                    OleDbDataAdapter extend = new OleDbDataAdapter(cmd1);
                    DataTable tab = new DataTable();
                    extend.Fill(tab);
                    CurrentTable.DataSource = tab;
                    //CE();


                }
                else if (scourse.Text == "Bachelor of Industrial Engineering") 
                {
                    OleDbCommand cmd1 = new OleDbCommand();
                    cmd1.Connection = conn;
                    cmd1.CommandText = "SELECT YearLevel,SubjectCode,SubjectTitle,TotalUnits FROM IE";
                    OleDbDataAdapter extend = new OleDbDataAdapter(cmd1);
                    DataTable tab = new DataTable();
                    extend.Fill(tab);
                    CurrentTable.DataSource = tab; 
                    
                }
              else if (scourse.Text == "Bachelor of Computer Engineering")
                {
                    OleDbCommand cmd1 = new OleDbCommand();
                    cmd1.Connection = conn;
                    cmd1.CommandText = "SELECT YearLevel,SubjectCode,SubjectTitle,TotalUnits FROM CpE";
                    OleDbDataAdapter extend = new OleDbDataAdapter(cmd1);
                    DataTable tab = new DataTable();
                    extend.Fill(tab);
                    CurrentTable.DataSource = tab;
                    //CPE
                }

                //------
                Status.Text = "CONNECTED!";
                conn.Close();
            }


            catch (Exception ex)
            {
              Status.Text = "NOT CONNECTED!";
                MessageBox.Show("ERROR! Kindly contact a Technician!!!                         " + ex);
            }

            //-------------------------------------------------------------------------------------
            {
                try
                {

                    conn.Open();

                    OleDbCommand cmd = new OleDbCommand();
                    cmd.Connection = conn;

                    if (scourse.Text == "Bachelor of Computer Engineering")
                    {
                        if (syear.Text == "1st Year")
                        {
                            if (ssem.Text == "1st")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CpE where YearLevel = '1ST' and Semester = '1ST'";
                            }
                            else if (ssem.Text == "2nd")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CpE where YearLevel = '1ST' and Semester = '2ND'";
                            }
                        }
                        else if (syear.Text == "2nd Year")
                        {
                            if (ssem.Text == "1st")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CpE where YearLevel = '2ND' and Semester = '1ST'";
                            }
                            else if (ssem.Text == "2nd")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CpE where YearLevel = '2ND' and Semester = '2ND'";
                            }
                        }
                        else if (syear.Text == "3rd Year")
                        {
                            if (ssem.Text == "1st")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CpE where YearLevel = '3RD' and Semester = '1ST'";
                            }
                            else if (ssem.Text == "2nd")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CpE where YearLevel = '3RD' and Semester = '2ND'";
                            }
                        }
                        else if (syear.Text == "4th Year")
                        {
                            if (ssem.Text == "1st")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CpE where YearLevel = '4TH' and Semester = '1ST'";
                            }
                            else if (ssem.Text == "2nd")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CpE where YearLevel = '4TH' and Semester = '2ND'";
                            }
                        }
                        else if (syear.Text == "5th Year")
                        {
                            if (ssem.Text == "1st")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CpE where YearLevel = '5TH' and Semester = '1ST'";
                            }
                            else if (ssem.Text == "2nd")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CpE where YearLevel = '5TH' and Semester = '2ND'";
                            }
                        }
                    }
                    //-------------------------------------for ie -------------------------------------------------
                    if (scourse.Text == "Bachelor of Industrial Engineering")
                    {
                        if (syear.Text == "1st Year")
                        {
                            if (ssem.Text == "1st")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM IE where YearLevel = '1ST' and Semester = '1ST'";
                            }
                            else if (ssem.Text == "2nd")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM IE where YearLevel = '1ST' and Semester = '2ND'";
                            }
                        }
                        else if (syear.Text == "2nd Year")
                        {
                            if (ssem.Text == "1st")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM IE where YearLevel = '2ND' and Semester = '1ST'";
                            }
                            else if (ssem.Text == "2nd")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM IE where YearLevel = '2ND' and Semester = '2ND'";
                            }
                        }
                        else if (syear.Text == "3rd Year")
                        {
                            if (ssem.Text == "1st")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM IE where YearLevel = '3RD' and Semester = '1ST'";
                            }
                            else if (ssem.Text == "2nd")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM IE where YearLevel = '3RD' and Semester = '2ND'";
                            }
                        }
                        else if (syear.Text == "4th Year")
                        {
                            if (ssem.Text == "1st")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM IE where YearLevel = '4TH' and Semester = '1ST'";
                            }
                            else if (ssem.Text == "2nd")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM IE where YearLevel = '4TH' and Semester = '2ND'";
                            }
                        }
                        else if (syear.Text == "5th Year")
                        {
                            if (ssem.Text == "1st")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM IE where YearLevel = '5TH' and Semester = '1ST'";
                            }
                            else if (ssem.Text == "2nd")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM IE where YearLevel = '5TH' and Semester = '2ND'";
                            }
                        }
                    }
                    if (scourse.Text == "Bachelor of Civil Engineering")
                    {
                        if (syear.Text == "1st Year")
                        {
                            if (ssem.Text == "1st")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CE where YearLevel = '1ST' and Semester = '1ST'";
                            }
                            else if (ssem.Text == "2nd")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CE where YearLevel = '1ST' and Semester = '2ND'";
                            }
                        }
                        else if (syear.Text == "2nd Year")
                        {
                            if (ssem.Text == "1st")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CE where YearLevel = '2ND' and Semester = '1ST'";
                            }
                            else if (ssem.Text == "2nd")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CE where YearLevel = '2ND' and Semester = '2ND'";
                            }
                        }
                        else if (syear.Text == "3rd Year")
                        {
                            if (ssem.Text == "1st")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CE where YearLevel = '3RD' and Semester = '1ST'";
                            }
                            else if (ssem.Text == "2nd")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CE where YearLevel = '3RD' and Semester = '2ND'";
                            }
                        }
                        else if (syear.Text == "4th Year")
                        {
                            if (ssem.Text == "1st")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CE where YearLevel = '4TH' and Semester = '1ST'";
                            }
                            else if (ssem.Text == "2nd")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CE where YearLevel = '4TH' and Semester = '2ND'";
                            }
                        }
                        else if (syear.Text == "5th Year")
                        {
                            if (ssem.Text == "1st")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CE where YearLevel = '5TH' and Semester = '1ST'";
                            }
                            else if (ssem.Text == "2nd")
                            {
                                cmd.CommandText = "SELECT SubjectCode,SubjectTitle,TotalUnits,YearLevel,Semester FROM CE where YearLevel = '5TH' and Semester = '2ND'";
                            }
                        }
                    }
                    
                    

                    cmd.ExecuteNonQuery();
                    DataTable dt = new DataTable();
                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                    da.Fill(dt);
                    SearchTable.DataSource = dt;

                    if (SearchTable.Columns.Count > 1)
                    {
                        SearchTable.Columns[3].Visible = false;
                        SearchTable.Columns[4].Visible = false;
                    }

                    conn.Close();
                }

                catch (Exception ex)
                {
                    MessageBox.Show("ERROR! Kindly contact a Technician!!!                         " + ex);
                }
            }
        }

        private void SearchB_Click(object sender, EventArgs e)
        {
            try
            {

                conn.Open();

                OleDbCommand cmd = new OleDbCommand();
                cmd.Connection = conn;

                cmd.CommandText = "SELECT * FROM StudentList where YearLevel = '1ST'";
                cmd.ExecuteNonQuery();
                DataTable dt = new DataTable();
                OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                da.Fill(dt);
                SearchTable.DataSource = dt;
                conn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("ERROR! Kindly contact a Technician!!!                         " + ex);
            }
        }

        private void LogoutB_Click(object sender, EventArgs e)
        {
            this.Hide();
            login back = new login();
            back.ShowDialog();
        }
        public void CE()
        {/*
            //-- Storage
            OleDbCommand cmd2 = new OleDbCommand();
            cmd2.Connection = conn;
            cmd2.CommandText = "SELECT * FROM CE";
            OleDbDataAdapter extend1 = new OleDbDataAdapter(cmd2);
            DataTable tab1 = new DataTable();
            extend1.Fill(tab1);
            storage.DataSource = tab1;
            // -- Passed
            var s = storage.Rows[1].Cells[j].Value;
            String sa = s.ToString();*/


        }

        private void SearchTable_SelectionChanged(object sender, EventArgs e)
        {
         
            DataRowView _drv = (DataRowView)this.SearchTable.CurrentRow.DataBoundItem;
            DataRow _dr = _drv.Row;


            this.lblCode.Text = _dr[0].ToString();
            this.lblSubject.Text = _dr[1].ToString();
            this.lblUnits.Text = _dr[2].ToString();

        }

        private DataTable TableReserve = new DataTable();
        private void btnAll_Click(object sender, EventArgs e)
        {
            if (this.SearchTable.RowCount > 0)
            {
                DataTable SourceTable = this.SearchTable.DataSource as DataTable;
                this.TableReserve = SourceTable.Copy();
                this.ReserveTable.DataSource = TableReserve;
            }
            if (SearchTable.Columns.Count > 1)
            {
                ReserveTable.Columns[3].Visible = false;
                ReserveTable.Columns[4].Visible = false;
            }
        }

        private void AddB_Click(object sender, EventArgs e)
        {


            try
            {
                if (this.SearchTable.RowCount == 0)
                {
                    return;
                }

                if(this.TableReserve.Rows.Count == 0)
                {
                    foreach(DataGridViewColumn col in this.SearchTable.Columns)
                    {
                        this.TableReserve.Columns.Add(col.HeaderText);
                    }
                }
                if (SearchTable.Columns.Count > 1)
                {
                    ReserveTable.Columns[3].Visible = false;
                    ReserveTable.Columns[4].Visible = false;
                }

       

                DataRowView _drv = (DataRowView)this.SearchTable.CurrentRow.DataBoundItem;
                DataRow _dr = _drv.Row;



                this.TableReserve.Rows.Add(_dr[0].ToString(), _dr[1].ToString(),
                    _dr[2].ToString());
                this.ReserveTable.DataSource = TableReserve;

            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR! Kindly contact a Technician!!!                         " + ex);
            }

        }

        private void DropB_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ReserveTable.RowCount == 0)
                {
                    return;
                }

                foreach(DataGridViewRow row in this.ReserveTable.SelectedRows)
                {
                    this.ReserveTable.Rows.RemoveAt(row.Index);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR! Kindly contact a Technician!!!                         " + ex);
            }
        }

        private void RegisterB_Click(object sender, EventArgs e)
        {

                try
                {
                  //  conn.Open();
                    OleDbCommand cmd = new OleDbCommand();
                    cmd.Connection = connreg;
                    OleDbCommand cmd1 = new OleDbCommand();
                    cmd1.Connection = conn;

                    for (int i = 0; i < ReserveTable.Rows.Count; i++)
                    {
                        cmd.CommandText = "insert into " + sname2.Text + "(Student_ID,Subject_Code,Subject,Units,YearLevel,Semester) VALUES('" + sid.Text + "','" + ReserveTable.Rows[i].Cells[0].Value + "','" + ReserveTable.Rows[i].Cells[1].Value + "','" + ReserveTable.Rows[i].Cells[2].Value + "','" + ReserveTable.Rows[i].Cells[3].Value + "','" + ReserveTable.Rows[i].Cells[4].Value + "')";
                        connreg.Open();
                        cmd.ExecuteNonQuery();
                        connreg.Close();
                    }
                    btnprint.Visible = true;
                    conn.Open();
                    cmd1.CommandText = "UPDATE StudentList SET LINKING = '"+ sid.Text +"' WHERE SID = '"+ sid.Text +"'";
                    cmd1.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("Registered!");
                    this.Hide();
                    login back = new login();
                    back.ShowDialog();
                    

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!                         " + ex);
                
                }
        }
     
    

        private void label3_Click(object sender, EventArgs e)
        {

        }
        
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        Bitmap bmp;
        private void btnprint_Click(object sender, EventArgs e)
        {
            /*
            REGPrintPreviewDialog.Document = REGPrintDocument;
            int height = ReserveTable.Height;
            ReserveTable.Height = ReserveTable.RowCount * ReserveTable.RowTemplate.Height * 2;
            bmp = new Bitmap(ReserveTable.Width, ReserveTable.Height);
            ReserveTable.DrawToBitmap(bmp, new Rectangle(0, 0, ReserveTable.Width, ReserveTable.Height));
            ReserveTable.Height = height;
            
            REGPrintPreviewDialog.ShowDialog();
            */
        }

        private void REGPrintDocument_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
        //--- Images---
            e.Graphics.DrawImage(bmp, 315, 200);
            Bitmap PerpsLogo = Properties.Resources.uni;
            Bitmap COE = Properties.Resources.engi;
            Image newCOE = COE;
            Image newPerpsLogo = PerpsLogo;
            e.Graphics.DrawImage(newPerpsLogo, 30, 25, newPerpsLogo.Width, newPerpsLogo.Height); //----- Perpetual LOGO
            e.Graphics.DrawImage(newCOE, 725, 25, newCOE.Width, newCOE.Height); // --------------- COE Logo
            e.Graphics.DrawString("University Of Perpetual Help System JONELTA- GMA", new Font("Old English Text MT", 16, FontStyle.Bold), Brushes.Black, new Point(130, 45));
            e.Graphics.DrawString("Brgy. San Grabriel, General Mariano Alvarez, Cavite", new Font("Arial", 14, FontStyle.Regular), Brushes.Black, new Point(190, 75));
            e.Graphics.DrawString("College Of Engineering", new Font("Arial", 14, FontStyle.Underline), Brushes.Black, new Point(315, 105));
            e.Graphics.DrawString("_______________________________________________________________________", new Font("Arial", 14, FontStyle.Underline), Brushes.Black, new Point(25, 150));
            

        }

        private void storage_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void SearchTable_Click(object sender, EventArgs e)
        {

        }

        private void SearchTable_CurrentCellChanged(object sender, EventArgs e)
        {

        }

        private void SearchTable_MouseCaptureChanged(object sender, EventArgs e)
        {

        }

        private void SearchTable_MouseEnter(object sender, EventArgs e)
        {
           
        }

        private void sname2_Click(object sender, EventArgs e)
        {

        }

        private void userid_Click(object sender, EventArgs e)
        {

        }

        private void SearchTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void ReserveTable_EnabledChanged(object sender, EventArgs e)
        {
            
        }

        private void CurrentTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

    }
}
