using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Lab_Report_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // String
                string name = textBox1.Text;

                // Integer
                int age = int.Parse(textBox2.Text);

                // Double
                double gpa = double.Parse(textBox3.Text);

                // Char
                char grade = textBox4.Text[0];

                // Boolean
                bool isEnrolled = checkBox1.Checked;

                // Output message
                string message = "Student Information:\n\n" +
                                 "Name: " + name + "\n" +
                                 "Age: " + age + "\n" +
                                 "GPA: " + gpa + "\n" +
                                 "Grade: " + grade + "\n" +
                                 "Enrolled: " + isEnrolled + "\n\n" +

                               "\n\n--- Data Type Explanation ---" +
                "\nString: Stores text (Name)" +
                "\nInteger: Used for whole numbers (Age)" +
                "\nDouble: Used for decimal values (GPA)" +
                "\nCharacter: Stores a single letter (Grade)" +
                "\nBoolean: Stores true/false (Enrollment status)";

                MessageBox.Show(message);
            }
            catch (Exception)
            {
                MessageBox.Show("Please enter valid data in all fields!");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}