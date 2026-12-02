namespace Assignment4._2._1
{
    partial class TeacherForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            StudentIdTextBox = new TextBox();
            StudentNameTextBox = new TextBox();
            GpaTextBox = new TextBox();
            AddButton = new Button();
            DeleteButton = new Button();
            StudentGridView = new DataGridView();
            HighestGpaLabel = new Label();
            studentIdLabel = new Label();
            studentNameLabel = new Label();
            gpaLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)StudentGridView).BeginInit();
            SuspendLayout();
            // 
            // StudentIdTextBox
            // 
            StudentIdTextBox.Location = new Point(43, 99);
            StudentIdTextBox.Margin = new Padding(6, 7, 6, 7);
            StudentIdTextBox.Name = "StudentIdTextBox";
            StudentIdTextBox.Size = new Size(253, 43);
            StudentIdTextBox.TabIndex = 3;
            // 
            // StudentNameTextBox
            // 
            StudentNameTextBox.Location = new Point(343, 99);
            StudentNameTextBox.Margin = new Padding(6, 7, 6, 7);
            StudentNameTextBox.Name = "StudentNameTextBox";
            StudentNameTextBox.Size = new Size(338, 43);
            StudentNameTextBox.TabIndex = 4;
            // 
            // GpaTextBox
            // 
            GpaTextBox.Location = new Point(729, 99);
            GpaTextBox.Margin = new Padding(6, 7, 6, 7);
            GpaTextBox.Name = "GpaTextBox";
            GpaTextBox.Size = new Size(167, 43);
            GpaTextBox.TabIndex = 5;
            // 
            // AddButton
            // 
            AddButton.Location = new Point(943, 94);
            AddButton.Margin = new Padding(6, 7, 6, 7);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(171, 67);
            AddButton.TabIndex = 6;
            AddButton.Text = "Add";
            AddButton.Click += AddButton_Click;
            // 
            // DeleteButton
            // 
            DeleteButton.Location = new Point(1136, 94);
            DeleteButton.Margin = new Padding(6, 7, 6, 7);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(171, 67);
            DeleteButton.TabIndex = 7;
            DeleteButton.Text = "Delete";
            DeleteButton.Click += DeleteButton_Click;
            // 
            // StudentGridView
            // 
            StudentGridView.AllowUserToAddRows = false;
            StudentGridView.AllowUserToDeleteRows = false;
            StudentGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            StudentGridView.ColumnHeadersHeight = 52;
            StudentGridView.Location = new Point(43, 222);
            StudentGridView.Margin = new Padding(6, 7, 6, 7);
            StudentGridView.MultiSelect = false;
            StudentGridView.Name = "StudentGridView";
            StudentGridView.ReadOnly = true;
            StudentGridView.RowHeadersWidth = 92;
            StudentGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            StudentGridView.Size = new Size(1264, 617);
            StudentGridView.TabIndex = 8;
            // 
            // HighestGpaLabel
            // 
            HighestGpaLabel.AutoSize = true;
            HighestGpaLabel.Location = new Point(43, 876);
            HighestGpaLabel.Margin = new Padding(6, 0, 6, 0);
            HighestGpaLabel.Name = "HighestGpaLabel";
            HighestGpaLabel.Size = new Size(237, 37);
            HighestGpaLabel.TabIndex = 9;
            HighestGpaLabel.Text = "Highest GPA: none";
            // 
            // studentIdLabel
            // 
            studentIdLabel.AutoSize = true;
            studentIdLabel.Location = new Point(43, 49);
            studentIdLabel.Margin = new Padding(6, 0, 6, 0);
            studentIdLabel.Name = "studentIdLabel";
            studentIdLabel.Size = new Size(141, 37);
            studentIdLabel.TabIndex = 0;
            studentIdLabel.Text = "Student ID";
            // 
            // studentNameLabel
            // 
            studentNameLabel.AutoSize = true;
            studentNameLabel.Location = new Point(343, 49);
            studentNameLabel.Margin = new Padding(6, 0, 6, 0);
            studentNameLabel.Name = "studentNameLabel";
            studentNameLabel.Size = new Size(186, 37);
            studentNameLabel.TabIndex = 1;
            studentNameLabel.Text = "Student Name";
            // 
            // gpaLabel
            // 
            gpaLabel.AutoSize = true;
            gpaLabel.Location = new Point(729, 49);
            gpaLabel.Margin = new Padding(6, 0, 6, 0);
            gpaLabel.Name = "gpaLabel";
            gpaLabel.Size = new Size(66, 37);
            gpaLabel.TabIndex = 2;
            gpaLabel.Text = "GPA";
            // 
            // TeacherForm
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1472, 1421);
            Controls.Add(studentIdLabel);
            Controls.Add(studentNameLabel);
            Controls.Add(gpaLabel);
            Controls.Add(StudentIdTextBox);
            Controls.Add(StudentNameTextBox);
            Controls.Add(GpaTextBox);
            Controls.Add(AddButton);
            Controls.Add(DeleteButton);
            Controls.Add(StudentGridView);
            Controls.Add(HighestGpaLabel);
            Margin = new Padding(6, 7, 6, 7);
            Name = "TeacherForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Teacher Student Management";
            Load += TeacherForm_Load;
            ((System.ComponentModel.ISupportInitialize)StudentGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox StudentIdTextBox;
        private TextBox StudentNameTextBox;
        private TextBox GpaTextBox;
        private Button AddButton;
        private Button DeleteButton;
        private DataGridView StudentGridView;
        private Label HighestGpaLabel;
        private Label studentIdLabel;
        private Label studentNameLabel;
        private Label gpaLabel;
    }
}
