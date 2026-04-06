using System.Xml.Linq;

namespace Lab_Report_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox2.Text;
            int age = Convert.ToInt32(textBox4.Text);
            double gpa = Convert.ToDouble(textBox3.Text);
            char grade = Convert.ToChar(textBox1.Text);
            bool isEnrolled = Convert.ToBoolean(maskedTextBox1.Text);

            // Show data using MessageBox
            MessageBox.Show(
                "Student Name: " + name + "\n" +
                "Age (Integer): " + age + " - Integer is used for whole numbers\n" +
                "GPA (Double): " + gpa + " - Double is used for decimal values\n" +
                "Grade (Char): " + grade + " - Char stores a single character\n" +
                "Is Enrolled (Boolean): " + isEnrolled + " - Boolean stores true/false"
            );
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
