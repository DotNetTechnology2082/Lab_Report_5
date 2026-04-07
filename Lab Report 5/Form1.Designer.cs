namespace Lab_Report_5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.txtGPA = new System.Windows.Forms.TextBox();
            this.txtGrade = new System.Windows.Forms.TextBox();
            this.chkEnrolled = new System.Windows.Forms.CheckBox();
            this.btnShowData = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblGPA = new System.Windows.Forms.Label();
            this.lblGrade = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblName (String)
            // 
            this.lblName.Location = new System.Drawing.Point(20, 20);
            this.lblName.Text = "Name (String):";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(150, 20);
            this.txtName.Size = new System.Drawing.Size(150, 20);
            // 
            // lblAge (Integer)
            // 
            this.lblAge.Location = new System.Drawing.Point(20, 55);
            this.lblAge.Text = "Age (Int):";
            // 
            // txtAge
            // 
            this.txtAge.Location = new System.Drawing.Point(150, 55);
            this.txtAge.Size = new System.Drawing.Size(150, 20);
            // 
            // lblGPA (Double)
            // 
            this.lblGPA.Location = new System.Drawing.Point(20, 90);
            this.lblGPA.Text = "GPA (Double):";
            // 
            // txtGPA
            // 
            this.txtGPA.Location = new System.Drawing.Point(150, 90);
            this.txtGPA.Size = new System.Drawing.Size(150, 20);
            // 
            // lblGrade (Char)
            // 
            this.lblGrade.Location = new System.Drawing.Point(20, 125);
            this.lblGrade.Text = "Grade (Char):";
            // 
            // txtGrade
            // 
            this.txtGrade.Location = new System.Drawing.Point(150, 125);
            this.txtGrade.Size = new System.Drawing.Size(50, 20);
            // 
            // chkEnrolled (Boolean)
            // 
            this.chkEnrolled.Location = new System.Drawing.Point(150, 160);
            this.chkEnrolled.Text = "Is Enrolled?";
            // 
            // btnShowData
            // 
            this.btnShowData.Location = new System.Drawing.Point(100, 200);
            this.btnShowData.Size = new System.Drawing.Size(120, 35);
            this.btnShowData.Text = "Show Data";
            this.btnShowData.Click += new System.EventHandler(this.btnShowData_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(350, 270);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblAge);
            this.Controls.Add(this.txtAge);
            this.Controls.Add(this.lblGPA);
            this.Controls.Add(this.txtGPA);
            this.Controls.Add(this.lblGrade);
            this.Controls.Add(this.txtGrade);
            this.Controls.Add(this.chkEnrolled);
            this.Controls.Add(this.btnShowData);
            this.Text = "Data Types Usage";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.TextBox txtGPA;
        private System.Windows.Forms.TextBox txtGrade;
        private System.Windows.Forms.CheckBox chkEnrolled;
        private System.Windows.Forms.Button btnShowData;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblGPA;
        private System.Windows.Forms.Label lblGrade;
    }
}