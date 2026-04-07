using System;
using System.Windows.Forms;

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
            try
            {
                // DECLARING VARIABLES WITH APPROPRIATE DATA TYPES

                // String: Stores text
                string studentName = txtName.Text;

                // Integer: Stores whole numbers
                int age = Convert.ToInt32(txtAge.Text);

                // Double: Stores decimal values (GPA)
                double gpa = Convert.ToDouble(txtGPA.Text);

                // Char: Stores a single character (e.g., 'A')
                char grade = Convert.ToChar(txtGrade.Text);

                // Boolean: Stores true or false
                bool isEnrolled = chkEnrolled.Checked;

                // DISPLAYING THE DATA WITH EXPLANATIONS
                string output = "DATA TYPE SUMMARY:\n\n" +
                    $"Name: {studentName} -> [String: Used for text sequence]\n" +
                    $"Age: {age} -> [Integer: Used for whole numbers]\n" +
                    $"GPA: {gpa} -> [Double: Used for decimal/precision numbers]\n" +
                    $"Grade: {grade} -> [Char: Used for a single character]\n" +
                    $"Enrolled: {isEnrolled} -> [Boolean: Used for true/false values]";

                MessageBox.Show(output, "Lab Report 5 - Data Types", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("Please enter valid data in all fields.\n\n" +
                    "Tip: Age must be a whole number, GPA a decimal, and Grade a single letter.",
                    "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}