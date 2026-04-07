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
            // --- Variable Declarations with proper identifiers ---
            string studentName;
            int age;
            double gpa;
            char grade;
            bool isEnrolled;

            // --- Input Validation & Parsing ---
            studentName = txtName.Text.Trim();

            if (!int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show("Please enter a valid Integer for Age.", "Input Error");
                return;
            }

            if (!double.TryParse(txtGPA.Text, out gpa))
            {
                MessageBox.Show("Please enter a valid Double for GPA.", "Input Error");
                return;
            }

            if (txtGrade.Text.Length != 1)
            {
                MessageBox.Show("Please enter a single Character for Grade (A/B/C/D/F).", "Input Error");
                return;
            }
            grade = char.ToUpper(txtGrade.Text[0]);

            if (!bool.TryParse(txtEnrolled.Text, out isEnrolled))
            {
                MessageBox.Show("Please enter true or false for Is Enrolled.", "Input Error");
                return;
            }

            // --- Display Results with Explanations ---
            lblResult.Text =
                $"=== Data Type Results ===\n\n" +
                $"[String]  studentName  = \"{studentName}\"\n" +
                $"          → String stores text/sequence of characters. Used for names, sentences.\n\n" +
                $"[Integer] age          = {age}\n" +
                $"          → Integer stores whole numbers (no decimals). Used for age, count.\n\n" +
                $"[Double]  gpa          = {gpa:F2}\n" +
                $"          → Double stores decimal numbers with high precision. Used for GPA, height.\n\n" +
                $"[Char]    grade        = '{grade}'\n" +
                $"          → Char stores a single character. Used for grade letters, symbols.\n\n" +
                $"[Boolean] isEnrolled   = {isEnrolled}\n" +
                $"          → Boolean stores true or false. Used for yes/no, on/off conditions.";
        }
    }
}