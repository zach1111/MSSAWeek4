namespace Assignment4._2._1
/*
 Design a mini learning management for Teacher Role. Allow the Teacher to login. If the User id is “Teacher” and password “Admin”
allow the user to get into the system and open another form. Allow teacher to add student with following fields:
Student Id
Student name
GPA
Use any suitable generic list to save students in it.
Save the details of the student with highest GPA in a text file.
Allow teacher to delete the student.
* Write class for Student and include necessary properties in them.
**If you want more properties in Student add them as needed.
*/
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            if (UserIdTextBox.Text.Trim() == "Teacher" &&
                PasswordTextBox.Text == "Admin")
            {

                using TeacherForm teacherForm = new TeacherForm();
                Hide();
                teacherForm.ShowDialog();
                Show();
            }
            else
            {
                MessageBox.Show(
                    "Invalid user ID or password.",
                    "Login Failed",
                    MessageBoxButtons.OK);

            }
        }


    }
}
