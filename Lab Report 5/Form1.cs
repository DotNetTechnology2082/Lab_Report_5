namespace Lab_Report_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Name = textBox1.Text;
            int age = Convert.ToInt32(textBox2.Text);
            double gpa = Convert.ToDouble(textBox3.Text);
            char grade = Convert.ToChar(textBox4.Text);
            bool isEnrolled = Convert.ToBoolean(textBox5.Text);

            MessageBox.Show(
                "Student Name (String): " + Name + "\n" +
                "Age (Integer): " + age + " ? Integer is used for whole numbers\n" +
                "GPA (Double): " + gpa + " ? Double is used for decimal values\n" +
                "Grade (Character): " + grade + " ? Char is used for single letters\n" +
                "Is Enrolled (Boolean): " + isEnrolled + " ? Boolean is used for True/False"
            );
        }
    }
}
