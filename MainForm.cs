using System.ComponentModel;

namespace VPLAssistPlus
{
    public partial class MainForm : Form
    {
        private List<Student> _allStudents = new();
        private BindingSource _bindingSource = new();

        public MainForm()
        {
            InitializeComponent();
            
            // Wire up events
            this.Load += MainForm_Load;
            
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;
            btnSearch.Click += BtnSearch_Click;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            dgvStudents.CellClick += DgvStudents_CellClick;
            dgvStudents.DataError += DgvStudents_DataError;
        }

        private async void MainForm_Load(object? sender, EventArgs e)
        {
            // Multithreading: Load data in background to keep UI responsive
            lblLoading.Visible = true;
            dgvStudents.Enabled = false;

            try
            {
                // Run IO operation on a thread pool thread
                var data = await Task.Run(() => 
                {
                    // Simulated delay to demonstrate threading
                    Thread.Sleep(1500); 
                    return JsonStorage.Load();
                });

                _allStudents = data;
                BindGrid(_allStudents);
                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                lblLoading.Visible = false;
                dgvStudents.Enabled = true;
            }
        }

        // ---------------------- EVENTS ----------------------

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out Student student)) return;

            // Check duplicate ID
            if (_allStudents.Any(s => s.Id == student.Id))
            {
                MessageBox.Show("A student with this ID already exists.", "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _allStudents.Add(student);
            JsonStorage.Save(_allStudents);
            BindGrid(_allStudents);
            UpdateSummary();
            ClearInputs();
            MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (!IsRowSelected(out int selectedIndex)) return;
            
            // We get the original object from the BindingSource
            var currentStudent = (Student)_bindingSource[selectedIndex];
            int originalId = currentStudent.Id;

            if (!ValidateInput(out Student updatedData)) return;

            // Prevent changing ID to another existing ID
            if (updatedData.Id != originalId && _allStudents.Any(s => s.Id == updatedData.Id))
            {
                MessageBox.Show("The new ID is already taken by another student.", "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Update properties
            currentStudent.Id = updatedData.Id;
            currentStudent.FullName = updatedData.FullName;
            currentStudent.Program = updatedData.Program;
            currentStudent.Semester = updatedData.Semester;
            currentStudent.Marks = updatedData.Marks;

            JsonStorage.Save(_allStudents);
            dgvStudents.Refresh(); // Refresh grid view
            UpdateSummary();
            ClearInputs();
            MessageBox.Show("Student updated successfully!", "VPLAssist+", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (!IsRowSelected(out int index)) return;

            var result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                var student = (Student)_bindingSource[index];
                _allStudents.Remove(student);
                JsonStorage.Save(_allStudents);
                
                // Re-bind to ensure list sync
                BindGrid(_allStudents);
                UpdateSummary();
                ClearInputs();
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
            // Also reset search
            txtSearch.Clear();
            BindGrid(_allStudents);
        }

        private void DgvStudents_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var student = (Student)_bindingSource[e.RowIndex];
                txtId.Text = student.Id.ToString();
                txtFullName.Text = student.FullName;
                cmbProgram.SelectedItem = student.Program;
                cmbSemester.SelectedItem = student.Semester.ToString();
                txtMarks.Text = student.Marks.ToString();
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            PerformSearch();
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            // Optional: Real-time search
            PerformSearch();
        }

        private void DgvStudents_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            // Suppress the default error dialog which occurs when list is modified during painting
            e.Cancel = true; 
        }

        // ---------------------- HELPERS ----------------------

        private void PerformSearch()
        {
            string query = txtSearch.Text.ToLower().Trim();
            if (string.IsNullOrEmpty(query))
            {
                if (_bindingSource.Count != _allStudents.Count)
                    BindGrid(_allStudents);
                return;
            }

            var filtered = _allStudents.Where(s => 
                s.FullName.ToLower().Contains(query) || 
                s.Id.ToString().Contains(query)
            ).ToList();

            BindGrid(filtered);
        }

        private void BindGrid(List<Student> data)
        {
            _bindingSource.DataSource = data;
            dgvStudents.DataSource = _bindingSource;
        }

        private bool ValidateInput(out Student student)
        {
            student = new Student();
            
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Invalid ID format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(cmbSemester.Text, out int sem))
            {
                MessageBox.Show("Please select a valid semester.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!double.TryParse(txtMarks.Text, out double marks))
            {
                MessageBox.Show("Invalid Marks format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            student.Id = id;
            student.FullName = txtFullName.Text.Trim();
            student.Program = cmbProgram.Text;
            student.Semester = sem;
            student.Marks = marks;

            if (!student.IsValid(out string error))
            {
                MessageBox.Show(error, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtFullName.Clear();
            cmbProgram.SelectedIndex = -1;
            cmbSemester.SelectedIndex = -1;
            txtMarks.Clear();
            dgvStudents.ClearSelection();
        }

        private bool IsRowSelected(out int index)
        {
            index = -1;
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student from the list first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            index = dgvStudents.SelectedRows[0].Index;
            return true;
        }

        private void UpdateSummary()
        {
            var list = (List<Student>)_bindingSource.DataSource;
            
            lblCount.Text = $"Total Students: {list.Count}";
            
            if (list.Any())
            {
                lblAvg.Text = $"Average Marks: {list.Average(s => s.Marks):F2}";
                var highest = list.MaxBy(s => s.Marks);
                var lowest = list.MinBy(s => s.Marks);
                lblHighLow.Text = $"Best: {highest?.FullName} ({highest?.Marks})\nLowest: {lowest?.FullName} ({lowest?.Marks})";
            }
            else
            {
                lblAvg.Text = "Average Marks: 0.00";
                lblHighLow.Text = "Highest: N/A\nLowest: N/A";
            }
        }
    }
}
