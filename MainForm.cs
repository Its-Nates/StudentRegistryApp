using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace StudentRegistryApp
{
    public partial class MainForm : Form
    {
        private readonly StudentRepository _repository;
        private int? _selectedStudentId = null;

        public MainForm()
        {
            InitializeComponent();
            string connStr = @"Server=(localdb)\MSSQLLocalDB;Database=StudentRegistryDB;Trusted_Connection=True;TrustServerCertificate=True;";
            _repository = new StudentRepository(connStr);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                dgvStudents.DataSource = _repository.GetAll();
                ClearInputs();
                lblStatus.Text = "Records loaded successfully.";
            }
            catch (SqlException)
            {
                MessageBox.Show("Unable to connect to the database. Please check your database service and try again.",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Database connection failed.";
            }
        }

        private bool TryBuildStudentFromInputs(out Student student)
        {
            student = null;

            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtCourse.Text))
            {
                MessageBox.Show("Full Name and Course are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtYearLevel.Text.Trim(), out int yearLevel))
            {
                MessageBox.Show("Year Level must be a valid whole number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                student = new Student
                {
                    FullName = txtFullName.Text,
                    Course = txtCourse.Text,
                    YearLevel = yearLevel
                };
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryBuildStudentFromInputs(out Student student)) return;

            try
            {
                if (_repository.Add(student))
                {
                    LoadStudents();
                    lblStatus.Text = $"Added student: {student.FullName}";
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Database error occurred while adding the record.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedStudentId == null)
            {
                MessageBox.Show("Please select a student record from the table first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!TryBuildStudentFromInputs(out Student student)) return;
            student.StudentId = _selectedStudentId.Value;

            try
            {
                if (_repository.Update(student))
                {
                    LoadStudents();
                    lblStatus.Text = $"Updated student ID {student.StudentId}.";
                }
                else
                {
                    MessageBox.Show("Record no longer exists.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Database error occurred while updating the record.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedStudentId == null)
            {
                MessageBox.Show("Please select a student record to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to delete Student ID {_selectedStudentId} ({txtFullName.Text})?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                lblStatus.Text = "Deletion canceled.";
                return;
            }

            try
            {
                int deletedId = _selectedStudentId.Value;
                if (_repository.Delete(deletedId))
                {
                    LoadStudents();
                    lblStatus.Text = $"Deleted student ID {deletedId}.";
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Database error occurred while deleting the record.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow?.DataBoundItem is Student selected)
            {
                _selectedStudentId = selected.StudentId;
                txtFullName.Text = selected.FullName;
                txtCourse.Text = selected.Course;
                txtYearLevel.Text = selected.YearLevel.ToString();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
            lblStatus.Text = "Form cleared.";
        }

        private void ClearInputs()
        {
            _selectedStudentId = null;
            txtFullName.Clear();
            txtCourse.Clear();
            txtYearLevel.Clear();
            dgvStudents.ClearSelection();
        }
    }
}