using System.Xml.Linq;

namespace Lab_Report_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnShowData_Click(object sender, EventArgs e)
        {
            try
            {
               
                string studentName = textBox1.Text;
                int age = int.Parse(textBox2.Text);
                double gpa = double.Parse(textBox3.Text);
                char grade = Convert.ToChar(textBox4.Text);
                bool isEnrolled = bool.Parse(textBox5.Text);
                string explanation =
                    "Data Type Explanation:\n" +
                    "Integer: Used for whole numbers (Age)\n" +
                    "Double: Used for decimal numbers (GPA)\n" +
                    "Character: Used for single letters (Grade)\n" +
                    "String: Used for text (Student Name)\n" +
                    "Boolean: Used for true/false values (Is Enrolled)\n\n";
                string result =
                    explanation +
                    "Entered Data:\n" +
                    "Name: " + studentName + "\n" +
                    "Age: " + age + "\n" +
                    "GPA: " + gpa + "\n" +
                    "Grade: " + grade + "\n" +
                    "Enrolled: " + isEnrolled;

                MessageBox.Show(result, "Student Information");
            }
            catch (Exception)
            {
                MessageBox.Show("Please enter valid data in all fields!", "Error");
            }
        }
    }
}
