using System.ComponentModel;
using System.Globalization;

namespace Assignment4._2._1
{
    public partial class TeacherForm : Form
    {
        private readonly BindingList<Student> students = new BindingList<Student>();

        public TeacherForm()
        {
            InitializeComponent();
        }

        private void TeacherForm_Load(object sender, EventArgs e)
        {
            students.Add(new Student { StudentId = 1, StudentName = "Alex Johnson", GPA = 3.8 });
            students.Add(new Student { StudentId = 2, StudentName = "Maria Garcia", GPA = 3.5 });
            students.Add(new Student { StudentId = 3, StudentName = "Jordan Lee", GPA = 3.9 });

            StudentGridView.DataSource = students;
            SaveHighestGpaStudent();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(StudentIdTextBox.Text.Trim(), out int studentId) || studentId <= 0)
            {
                MessageBox.Show("Enter a valid positive Student ID.", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                StudentIdTextBox.Focus();
                return;
            }

            string studentName = StudentNameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(studentName))
            {
                MessageBox.Show("Enter the student's name.", "Missing Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                StudentNameTextBox.Focus();
                return;
            }

            if (!double.TryParse(GpaTextBox.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out double gpa) || gpa < 0 || gpa > 4)
            {
                MessageBox.Show("Enter a GPA from 0.0 through 4.0.", "Invalid GPA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                GpaTextBox.Focus();
                return;
            }

            if (students.Any(student => student.StudentId == studentId))
            {
                MessageBox.Show("A student with this ID already exists.", "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                StudentIdTextBox.Focus();
                return;
            }

            students.Add(new Student
            {
                StudentId = studentId,
                StudentName = studentName,
                GPA = gpa
            });

            SaveHighestGpaStudent();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            Student? selectedStudent = StudentGridView.CurrentRow?.DataBoundItem as Student;

            if (selectedStudent == null)
            {
                MessageBox.Show("Select a student to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            students.Remove(selectedStudent);
            SaveHighestGpaStudent();

            
        }

        private void SaveHighestGpaStudent()
        {
            string filePath = Path.Combine(Application.StartupPath, "highest_gpa_student.txt");

            if (students.Count == 0)
            {
                File.WriteAllText(filePath, "No students are currently saved.");
                HighestGpaLabel.Text = "Highest GPA: none";
                return;
            }

            Student highest = students.Aggregate((first, second) =>
                second.GPA > first.GPA ? second : first);

            string details = $"Student ID: {highest.StudentId}{Environment.NewLine}" +
                             $"Student Name: {highest.StudentName}{Environment.NewLine}" +
                             $"GPA: {highest.GPA:0.00}";

            File.WriteAllText(filePath, details);
            HighestGpaLabel.Text = $"Highest GPA: {highest.GPA:0.00} - {highest.StudentName}";
        }




    }
}
