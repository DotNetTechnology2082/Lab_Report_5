namespace Lab_Report_5
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            name = new TextBox();
            age = new TextBox();
            gpa = new TextBox();
            grade = new TextBox();
            isenrolled = new TextBox();
            btnShowData = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(263, 36);
            label1.Name = "label1";
            label1.Size = new Size(86, 15);
            label1.TabIndex = 0;
            label1.Text = "Student Details";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(61, 82);
            label2.Name = "label2";
            label2.Size = new Size(86, 15);
            label2.TabIndex = 1;
            label2.Text = "StudentName: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(61, 119);
            label3.Name = "label3";
            label3.Size = new Size(34, 15);
            label3.TabIndex = 2;
            label3.Text = "Age: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(59, 161);
            label4.Name = "label4";
            label4.Size = new Size(35, 15);
            label4.TabIndex = 3;
            label4.Text = "GPA: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(61, 202);
            label5.Name = "label5";
            label5.Size = new Size(44, 15);
            label5.TabIndex = 4;
            label5.Text = "Grade: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(59, 246);
            label6.Name = "label6";
            label6.Size = new Size(64, 15);
            label6.TabIndex = 5;
            label6.Text = "IsEnrolled: ";
            // 
            // name
            // 
            name.Location = new Point(200, 81);
            name.Name = "name";
            name.Size = new Size(100, 23);
            name.TabIndex = 6;
            // 
            // age
            // 
            age.Location = new Point(200, 119);
            age.Name = "age";
            age.Size = new Size(100, 23);
            age.TabIndex = 7;
            // 
            // gpa
            // 
            gpa.Location = new Point(200, 158);
            gpa.Name = "gpa";
            gpa.Size = new Size(100, 23);
            gpa.TabIndex = 8;
            // 
            // grade
            // 
            grade.Location = new Point(200, 199);
            grade.Name = "grade";
            grade.Size = new Size(100, 23);
            grade.TabIndex = 9;
            // 
            // isenrolled
            // 
            isenrolled.Location = new Point(200, 246);
            isenrolled.Name = "isenrolled";
            isenrolled.Size = new Size(100, 23);
            isenrolled.TabIndex = 10;
            // 
            // btnShowData
            // 
            btnShowData.Location = new Point(143, 301);
            btnShowData.Name = "btnShowData";
            btnShowData.Size = new Size(75, 23);
            btnShowData.TabIndex = 11;
            btnShowData.Text = "ShowData";
            btnShowData.UseVisualStyleBackColor = true;
            btnShowData.Click += btnShowData_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnShowData);
            Controls.Add(isenrolled);
            Controls.Add(grade);
            Controls.Add(gpa);
            Controls.Add(age);
            Controls.Add(name);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox name;
        private TextBox age;
        private TextBox gpa;
        private TextBox grade;
        private TextBox isenrolled;
        private Button btnShowData;
    }
}
