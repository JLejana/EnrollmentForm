namespace Enrollmentv1
{
    partial class Admin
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.adpass = new System.Windows.Forms.TextBox();
            this.aduser = new System.Windows.Forms.TextBox();
            this.bt1 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.bt2 = new System.Windows.Forms.Button();
            this.confile1 = new System.Windows.Forms.Label();
            this.confile2 = new System.Windows.Forms.Label();
            this.GB1 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.GB1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(82, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Username";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(84, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Password";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(168, 87);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // adpass
            // 
            this.adpass.Location = new System.Drawing.Point(143, 61);
            this.adpass.Name = "adpass";
            this.adpass.Size = new System.Drawing.Size(100, 20);
            this.adpass.TabIndex = 3;
            // 
            // aduser
            // 
            this.aduser.Location = new System.Drawing.Point(143, 35);
            this.aduser.Name = "aduser";
            this.aduser.Size = new System.Drawing.Size(100, 20);
            this.aduser.TabIndex = 4;
            // 
            // bt1
            // 
            this.bt1.Location = new System.Drawing.Point(226, 51);
            this.bt1.Name = "bt1";
            this.bt1.Size = new System.Drawing.Size(75, 23);
            this.bt1.TabIndex = 5;
            this.bt1.Text = "File 1";
            this.bt1.UseVisualStyleBackColor = true;
            this.bt1.Click += new System.EventHandler(this.btpath_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 56);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Database 1 :";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(26, 85);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Database 2 :";
            // 
            // bt2
            // 
            this.bt2.Location = new System.Drawing.Point(226, 80);
            this.bt2.Name = "bt2";
            this.bt2.Size = new System.Drawing.Size(75, 23);
            this.bt2.TabIndex = 8;
            this.bt2.Text = "File 2";
            this.bt2.UseVisualStyleBackColor = true;
            this.bt2.Click += new System.EventHandler(this.button2_Click);
            // 
            // confile1
            // 
            this.confile1.AutoSize = true;
            this.confile1.Location = new System.Drawing.Point(98, 56);
            this.confile1.Name = "confile1";
            this.confile1.Size = new System.Drawing.Size(100, 13);
            this.confile1.TabIndex = 9;
            this.confile1.Text = "NOT CONNECTED";
            // 
            // confile2
            // 
            this.confile2.AutoSize = true;
            this.confile2.Location = new System.Drawing.Point(98, 85);
            this.confile2.Name = "confile2";
            this.confile2.Size = new System.Drawing.Size(100, 13);
            this.confile2.TabIndex = 10;
            this.confile2.Text = "NOT CONNECTED";
            // 
            // GB1
            // 
            this.GB1.Controls.Add(this.button2);
            this.GB1.Controls.Add(this.label3);
            this.GB1.Controls.Add(this.confile2);
            this.GB1.Controls.Add(this.bt1);
            this.GB1.Controls.Add(this.confile1);
            this.GB1.Controls.Add(this.label4);
            this.GB1.Controls.Add(this.bt2);
            this.GB1.Location = new System.Drawing.Point(6, 125);
            this.GB1.Name = "GB1";
            this.GB1.Size = new System.Drawing.Size(327, 162);
            this.GB1.TabIndex = 11;
            this.GB1.TabStop = false;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(226, 121);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 11;
            this.button2.Text = "DONE";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(345, 299);
            this.Controls.Add(this.GB1);
            this.Controls.Add(this.aduser);
            this.Controls.Add(this.adpass);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Admin";
            this.Text = "Admin";
            this.Load += new System.EventHandler(this.Admin_Load);
            this.GB1.ResumeLayout(false);
            this.GB1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox adpass;
        private System.Windows.Forms.TextBox aduser;
        private System.Windows.Forms.Button bt1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button bt2;
        private System.Windows.Forms.Label confile1;
        private System.Windows.Forms.Label confile2;
        private System.Windows.Forms.GroupBox GB1;
        private System.Windows.Forms.Button button2;
    }
}