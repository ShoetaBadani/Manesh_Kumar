namespace VPLAssistPlus
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle gridStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlLeft = new System.Windows.Forms.Panel();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.cmbSemester = new System.Windows.Forms.ComboBox();
            this.cmbProgram = new System.Windows.Forms.ComboBox();
            this.txtMarks = new System.Windows.Forms.TextBox();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblMarks = new System.Windows.Forms.Label();
            this.lblSemester = new System.Windows.Forms.Label();
            this.lblProgram = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblId = new System.Windows.Forms.Label();
            
            this.pnlRight = new System.Windows.Forms.Panel();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblLoading = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            
            this.grpSummary = new System.Windows.Forms.GroupBox();
            this.lblHighLow = new System.Windows.Forms.Label();
            this.lblAvg = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();

            this.pnlLeft.SuspendLayout();
            this.grpInput.SuspendLayout();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.grpSummary.SuspendLayout();
            this.SuspendLayout();

            // 
            // MAIN FORM
            // 
            this.Text = "VPLAssist+ — Student Records";
            this.Size = new System.Drawing.Size(1000, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            // 
            // Left Panel (Inputs)
            // 
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Width = 360;
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(10);
            this.pnlLeft.Controls.Add(this.grpSummary);
            this.pnlLeft.Controls.Add(this.grpInput);

            // 
            // GroupBox Inputs
            // 
            this.grpInput.Text = "Manage Student";
            this.grpInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpInput.Height = 420;
            this.grpInput.Location = new System.Drawing.Point(10, 10);
            this.grpInput.Controls.Add(this.btnClear);
            this.grpInput.Controls.Add(this.btnDelete);
            this.grpInput.Controls.Add(this.btnUpdate);
            this.grpInput.Controls.Add(this.btnAdd);
            this.grpInput.Controls.Add(this.cmbSemester);
            this.grpInput.Controls.Add(this.cmbProgram);
            this.grpInput.Controls.Add(this.txtMarks);
            this.grpInput.Controls.Add(this.txtFullName);
            this.grpInput.Controls.Add(this.txtId);
            this.grpInput.Controls.Add(this.lblMarks);
            this.grpInput.Controls.Add(this.lblSemester);
            this.grpInput.Controls.Add(this.lblProgram);
            this.grpInput.Controls.Add(this.lblFullName);
            this.grpInput.Controls.Add(this.lblId);

            int startY = 30; int gap = 70;
            
            // ID
            this.lblId.Text = "Student ID:";
            this.lblId.Location = new System.Drawing.Point(15, startY);
            this.lblId.AutoSize = true;
            this.txtId.Location = new System.Drawing.Point(15, startY + 20);
            this.txtId.Width = 250;

            // Name
            startY += gap;
            this.lblFullName.Text = "Full Name:";
            this.lblFullName.Location = new System.Drawing.Point(15, startY);
            this.lblFullName.AutoSize = true;
            this.txtFullName.Location = new System.Drawing.Point(15, startY + 20);
            this.txtFullName.Width = 250;

            // Program
            startY += gap;
            this.lblProgram.Text = "Program:";
            this.lblProgram.Location = new System.Drawing.Point(15, startY);
            this.lblProgram.AutoSize = true;
            this.cmbProgram.Items.AddRange(new object[] { "BS(CS)", "BS(AI)", "BS(SE)", "BS(IT)" });
            this.cmbProgram.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProgram.Location = new System.Drawing.Point(15, startY + 20);
            this.cmbProgram.Width = 250;

            // Semester
            startY += gap;
            this.lblSemester.Text = "Semester (1-8):";
            this.lblSemester.Location = new System.Drawing.Point(15, startY);
            this.lblSemester.AutoSize = true;
            this.cmbSemester.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8" });
            this.cmbSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSemester.Location = new System.Drawing.Point(15, startY + 20);
            this.cmbSemester.Width = 110;

            // Marks
            this.lblMarks.Text = "Marks (0-100):";
            this.lblMarks.Location = new System.Drawing.Point(155, startY);
            this.lblMarks.AutoSize = true;
            this.txtMarks.Location = new System.Drawing.Point(155, startY + 20);
            this.txtMarks.Width = 110;

            // Buttons
            startY += gap + 10;
            this.btnAdd.Text = "Add";
            this.btnAdd.Location = new System.Drawing.Point(15, startY);
            this.btnAdd.Width = 80;
            this.btnAdd.Height = 35;
            this.btnAdd.BackColor = System.Drawing.Color.LightGreen;

            this.btnUpdate.Text = "Update";
            this.btnUpdate.Location = new System.Drawing.Point(105, startY);
            this.btnUpdate.Width = 80;
            this.btnUpdate.Height = 35;
            this.btnUpdate.BackColor = System.Drawing.Color.LightBlue;

            this.btnDelete.Text = "Delete";
            this.btnDelete.Location = new System.Drawing.Point(195, startY);
            this.btnDelete.Width = 80;
            this.btnDelete.Height = 35;
            this.btnDelete.BackColor = System.Drawing.Color.LightCoral;

            this.btnClear.Text = "Clear";
            this.btnClear.Location = new System.Drawing.Point(285, startY);
            this.btnClear.Width = 60;
            this.btnClear.Height = 35;

            // 
            // GroupBox Summary
            // 
            this.grpSummary.Text = "Analysis";
            this.grpSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpSummary.Height = 150;
            this.grpSummary.Location = new System.Drawing.Point(10, 390);
            this.grpSummary.Controls.Add(this.lblCount);
            this.grpSummary.Controls.Add(this.lblAvg);
            this.grpSummary.Controls.Add(this.lblHighLow);

            this.lblCount.Location = new System.Drawing.Point(15, 30);
            this.lblCount.Width = 250;
            this.lblCount.Text = "Total Students: 0";
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblAvg.Location = new System.Drawing.Point(15, 60);
            this.lblAvg.Width = 250;
            this.lblAvg.Text = "Average Marks: 0.00";
            this.lblAvg.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblHighLow.Location = new System.Drawing.Point(15, 90);
            this.lblHighLow.Width = 260;
            this.lblHighLow.Height = 50;
            this.lblHighLow.Text = "Highest: N/A\nLowest: N/A";

            // 
            // Top Panel (Search)
            // 
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 60;
            this.pnlTop.Padding = new System.Windows.Forms.Padding(10);
            this.pnlTop.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlTop.Controls.Add(this.lblSearch);
            this.pnlTop.Controls.Add(this.txtSearch);
            this.pnlTop.Controls.Add(this.btnSearch);
            this.pnlTop.Controls.Add(this.lblLoading);

            this.lblSearch.Text = "Search Name/ID:";
            this.lblSearch.Location = new System.Drawing.Point(10, 18);
            this.lblSearch.AutoSize = true;

            this.txtSearch.Location = new System.Drawing.Point(140, 15);
            this.txtSearch.Width = 220;
            
            this.btnSearch.Text = "Search";
            this.btnSearch.Location = new System.Drawing.Point(370, 14);
            this.btnSearch.Width = 90;
            
            this.lblLoading.Text = "Loading data...";
            this.lblLoading.Location = new System.Drawing.Point(480, 18);
            this.lblLoading.ForeColor = System.Drawing.Color.Red;
            this.lblLoading.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLoading.Visible = false;

            // 
            // Right Panel (Grid)
            // 
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Controls.Add(this.dgvStudents);
            this.pnlRight.Controls.Add(this.pnlTop);

            // 
            // DataGridView
            // 
            this.dgvStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.AllowUserToDeleteRows = false;
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.BackgroundColor = System.Drawing.Color.White;
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            // 
            // Adding Controls
            // 
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);

            this.pnlLeft.ResumeLayout(false);
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.grpSummary.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.GroupBox grpSummary;

        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtMarks;
        private System.Windows.Forms.ComboBox cmbProgram;
        private System.Windows.Forms.ComboBox cmbSemester;
        
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblProgram;
        private System.Windows.Forms.Label lblSemester;
        private System.Windows.Forms.Label lblMarks;

        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblLoading;

        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblAvg;
        private System.Windows.Forms.Label lblHighLow;
    }
}
