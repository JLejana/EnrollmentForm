namespace Enrollmentv1
{
    partial class Student_Faculty
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tbidfind = new System.Windows.Forms.TextBox();
            this.btnsearch = new System.Windows.Forms.Button();
            this.dgvsubject = new System.Windows.Forms.DataGridView();
            this.lblsubjectcode = new System.Windows.Forms.Label();
            this.tbgrade = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblsubject = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.snamev1 = new System.Windows.Forms.Label();
            this.sname = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.studentlist = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.syear = new System.Windows.Forms.Label();
            this.ssem = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvsubject)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.studentlist)).BeginInit();
            this.SuspendLayout();
            // 
            // tbidfind
            // 
            this.tbidfind.Location = new System.Drawing.Point(12, 193);
            this.tbidfind.Name = "tbidfind";
            this.tbidfind.Size = new System.Drawing.Size(192, 20);
            this.tbidfind.TabIndex = 0;
            // 
            // btnsearch
            // 
            this.btnsearch.Location = new System.Drawing.Point(218, 190);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(75, 23);
            this.btnsearch.TabIndex = 1;
            this.btnsearch.Text = "Search";
            this.btnsearch.UseVisualStyleBackColor = true;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // dgvsubject
            // 
            this.dgvsubject.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvsubject.Location = new System.Drawing.Point(303, 12);
            this.dgvsubject.Name = "dgvsubject";
            this.dgvsubject.Size = new System.Drawing.Size(432, 319);
            this.dgvsubject.TabIndex = 2;
            this.dgvsubject.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvsubject_CellClick);
            this.dgvsubject.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvsubject_CellContentClick);
            // 
            // lblsubjectcode
            // 
            this.lblsubjectcode.AutoSize = true;
            this.lblsubjectcode.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsubjectcode.ForeColor = System.Drawing.Color.Red;
            this.lblsubjectcode.Location = new System.Drawing.Point(33, 34);
            this.lblsubjectcode.Name = "lblsubjectcode";
            this.lblsubjectcode.Size = new System.Drawing.Size(40, 17);
            this.lblsubjectcode.TabIndex = 3;
            this.lblsubjectcode.Text = "####";
            // 
            // tbgrade
            // 
            this.tbgrade.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbgrade.Location = new System.Drawing.Point(100, 330);
            this.tbgrade.Name = "tbgrade";
            this.tbgrade.Size = new System.Drawing.Size(104, 22);
            this.tbgrade.TabIndex = 6;
            this.tbgrade.TextChanged += new System.EventHandler(this.tbgrade_TextChanged);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(210, 330);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 7;
            this.button2.Text = "Save";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 19);
            this.label1.TabIndex = 41;
            this.label1.Text = "Subject Code :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 19);
            this.label2.TabIndex = 43;
            this.label2.Text = "Subject :";
            // 
            // lblsubject
            // 
            this.lblsubject.AutoSize = true;
            this.lblsubject.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsubject.ForeColor = System.Drawing.Color.Red;
            this.lblsubject.Location = new System.Drawing.Point(33, 79);
            this.lblsubject.Name = "lblsubject";
            this.lblsubject.Size = new System.Drawing.Size(40, 17);
            this.lblsubject.TabIndex = 42;
            this.lblsubject.Text = "####";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 329);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 24);
            this.label3.TabIndex = 44;
            this.label3.Text = "Grade : ";
            // 
            // snamev1
            // 
            this.snamev1.AutoSize = true;
            this.snamev1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.snamev1.ForeColor = System.Drawing.Color.Red;
            this.snamev1.Location = new System.Drawing.Point(299, 334);
            this.snamev1.Name = "snamev1";
            this.snamev1.Size = new System.Drawing.Size(77, 19);
            this.snamev1.TabIndex = 46;
            this.snamev1.Text = ".................";
            // 
            // sname
            // 
            this.sname.AutoSize = true;
            this.sname.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sname.Location = new System.Drawing.Point(605, 336);
            this.sname.Name = "sname";
            this.sname.Size = new System.Drawing.Size(49, 19);
            this.sname.TabIndex = 45;
            this.sname.Text = "#####";
            this.sname.Visible = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblsubjectcode);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lblsubject);
            this.panel1.Location = new System.Drawing.Point(12, 219);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(281, 107);
            this.panel1.TabIndex = 47;
            // 
            // studentlist
            // 
            this.studentlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.studentlist.Location = new System.Drawing.Point(12, 12);
            this.studentlist.Name = "studentlist";
            this.studentlist.Size = new System.Drawing.Size(281, 172);
            this.studentlist.TabIndex = 48;
            this.studentlist.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.studentlist_CellClick);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(660, 332);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 49;
            this.button1.Text = "Logout";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // syear
            // 
            this.syear.AutoSize = true;
            this.syear.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.syear.ForeColor = System.Drawing.Color.Red;
            this.syear.Location = new System.Drawing.Point(477, 336);
            this.syear.Name = "syear";
            this.syear.Size = new System.Drawing.Size(58, 19);
            this.syear.TabIndex = 50;
            this.syear.Text = "Data_1";
            this.syear.Visible = false;
            // 
            // ssem
            // 
            this.ssem.AutoSize = true;
            this.ssem.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ssem.ForeColor = System.Drawing.Color.Red;
            this.ssem.Location = new System.Drawing.Point(541, 336);
            this.ssem.Name = "ssem";
            this.ssem.Size = new System.Drawing.Size(58, 19);
            this.ssem.TabIndex = 51;
            this.ssem.Text = "Data_2";
            this.ssem.Visible = false;
            // 
            // Student_Faculty
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PaleGreen;
            this.ClientSize = new System.Drawing.Size(747, 357);
            this.Controls.Add(this.ssem);
            this.Controls.Add(this.syear);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.studentlist);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.snamev1);
            this.Controls.Add(this.sname);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.tbgrade);
            this.Controls.Add(this.dgvsubject);
            this.Controls.Add(this.btnsearch);
            this.Controls.Add(this.tbidfind);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "Student_Faculty";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Student_Faculty";
            this.Load += new System.EventHandler(this.Student_Faculty_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvsubject)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.studentlist)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbidfind;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.DataGridView dgvsubject;
        private System.Windows.Forms.Label lblsubjectcode;
        private System.Windows.Forms.TextBox tbgrade;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblsubject;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label snamev1;
        private System.Windows.Forms.Label sname;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView studentlist;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label syear;
        private System.Windows.Forms.Label ssem;
    }
}