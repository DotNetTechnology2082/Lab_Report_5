namespace Lab_Report_5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblName = new Label();
            this.lblAge = new Label();
            this.lblGPA = new Label();
            this.lblGrade = new Label();
            this.lblEnrolled = new Label();

            this.txtName = new TextBox();
            this.txtAge = new TextBox();
            this.txtGPA = new TextBox();
            this.txtGrade = new TextBox();
            this.txtEnrolled = new TextBox();

            this.btnShowData = new Button();
            this.lblResult = new Label();

            this.SuspendLayout();

            // Title
            this.lblTitle.Text = "Student Data Entry";
            this.lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            this.lblTitle.Location = new Point(20, 15);
            this.lblTitle.Size = new Size(300, 30);

            // Name
            this.lblName.Text = "Student Name (String):";
            this.lblName.Location = new Point(20, 60);
            this.lblName.Size = new Size(200, 23);
            this.txtName.Location = new Point(230, 57);
            this.txtName.Size = new Size(180, 23);

            // Age
            this.lblAge.Text = "Age (Integer):";
            this.lblAge.Location = new Point(20, 100);
            this.lblAge.Size = new Size(200, 23);
            this.txtAge.Location = new Point(230, 97);
            this.txtAge.Size = new Size(180, 23);

            // GPA
            this.lblGPA.Text = "GPA (Double):";
            this.lblGPA.Location = new Point(20, 140);
            this.lblGPA.Size = new Size(200, 23);
            this.txtGPA.Location = new Point(230, 137);
            this.txtGPA.Size = new Size(180, 23);

            // Grade
            this.lblGrade.Text = "Grade (Char: A/B/C/D/F):";
            this.lblGrade.Location = new Point(20, 180);
            this.lblGrade.Size = new Size(200, 23);
            this.txtGrade.Location = new Point(230, 177);
            this.txtGrade.Size = new Size(180, 23);
            this.txtGrade.MaxLength = 1;

            // Enrolled
            this.lblEnrolled.Text = "Is Enrolled? (Boolean: true/false):";
            this.lblEnrolled.Location = new Point(20, 220);
            this.lblEnrolled.Size = new Size(200, 23);
            this.txtEnrolled.Location = new Point(230, 217);
            this.txtEnrolled.Size = new Size(180, 23);

            // Button
            this.btnShowData.Text = "Show Data";
            this.btnShowData.Location = new Point(230, 260);
            this.btnShowData.Size = new Size(120, 35);
            this.btnShowData.BackColor = Color.SteelBlue;
            this.btnShowData.ForeColor = Color.White;
            this.btnShowData.FlatStyle = FlatStyle.Flat;
            this.btnShowData.Click += new EventHandler(this.btnShowData_Click);

            // Result Label
            this.lblResult.Text = "";
            this.lblResult.Location = new Point(20, 310);
            this.lblResult.Size = new Size(740, 200);
            this.lblResult.Font = new Font("Segoe UI", 9);
            this.lblResult.AutoSize = false;

            // Form
            this.ClientSize = new Size(780, 530);
            this.Text = "Lab Report 5 - Identifiers and Data Types";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblName);   this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblAge);    this.Controls.Add(this.txtAge);
            this.Controls.Add(this.lblGPA);    this.Controls.Add(this.txtGPA);
            this.Controls.Add(this.lblGrade);  this.Controls.Add(this.txtGrade);
            this.Controls.Add(this.lblEnrolled); this.Controls.Add(this.txtEnrolled);
            this.Controls.Add(this.btnShowData);
            this.Controls.Add(this.lblResult);

            this.ResumeLayout(false);
        }

        private Label lblTitle, lblName, lblAge, lblGPA, lblGrade, lblEnrolled, lblResult;
        private TextBox txtName, txtAge, txtGPA, txtGrade, txtEnrolled;
        private Button btnShowData;
    }
}