namespace Lab_Report_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShowData_Click(object sender, EventArgs e)
        {
            string Name = name.Text;
            int Age = Convert.ToInt32(age.Text);
            double Gpa = Convert.ToDouble(gpa.Text);
            char Grade = Convert.ToChar(grade.Text);
            bool isEnrolled = Convert.ToBoolean(isenrolled.Text);

            // Display the student details in a message box
            MessageBox.Show($"Name: {Name}\nAge: {Age}\nGPA: {Gpa}\nGrade: {Grade}\nEnrolled: {isEnrolled}", "Student Details");



        }
    }
}