namespace Assignment4._1._1
{
    using System.ComponentModel;
    using System.Data;

    /*Design a personal phone /address book using Dictionary collection. Write a person class to store details of person like : FirstName , 
     * LastName , Mobile Phone , Work Phone and Address.
    Provide a grid to display all, add more, delete ( with confirmation message) and search by name.
    Search should show details of person searched. You may use the key as name of person.*/

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Dictionary<string, Person> phoneBook = new Dictionary<string, Person>();

            phoneBook.Add("John Doe", new Person { FirstName = "John", LastName = "Doe", MobilePhone = "123-456-7890", WorkPhone = "098-765-4321", Address = "123 Main St" });
            phoneBook.Add("Jane Smith", new Person { FirstName = "Jane", LastName = "Smith", MobilePhone = "555-555-5555", WorkPhone = "555-555-5556", Address = "456 Oak Ave" });
            phoneBook.Add("Mike Low", new Person { FirstName = "Mike", LastName = "Low", MobilePhone = "555-555-5557", WorkPhone = "555-555-5558", Address = "789 Pine Rd" });

            var table = new DataTable();
            table.Columns.Add("FirstName", typeof(string));
            table.Columns.Add("LastName", typeof(string));
            table.Columns.Add("MobilePhone", typeof(string));
            table.Columns.Add("WorkPhone", typeof(string));
            table.Columns.Add("Address", typeof(string));

            foreach (Person person in phoneBook.Values) 
            {
                table.Rows.Add(person.FirstName, person.LastName, person.MobilePhone, person.WorkPhone, person.Address);
            }

            dataGridView1.DataSource = table;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (dataGridView1.DataSource is not DataTable table)
            {
                return;
            }

            string searchText = textBox1.Text.Replace("'", "''");
            table.DefaultView.RowFilter = $"FirstName LIKE '{searchText}%' OR LastName LIKE '{searchText}%'";
        }


        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not DataRowView rowView)
            {
                MessageBox.Show("Select an entry to delete.");
                return;
            }

            string name = $"{rowView["FirstName"]} {rowView["LastName"]}";
            DialogResult answer = MessageBox.Show(
                $"Are you sure you want to delete {name}?",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer == DialogResult.Yes)
            {
                rowView.Row.Delete();
            }
        }


    }




    class Person
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MobilePhone { get; set; } = string.Empty;
        public string WorkPhone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }

}
