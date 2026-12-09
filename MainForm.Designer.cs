namespace StudentRegistryApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.TextBox txtCourse;
        private System.Windows.Forms.Label lblYearLevel;
        private System.Windows.Forms.TextBox txtYearLevel;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;

        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblCourse = new System.Windows.Forms.Label();
            this.txtCourse = new System.Windows.Forms.TextBox();
            this.lblYearLevel = new System.Windows.Forms.Label();
            this.txtYearLevel = new System.Windows.Forms.TextBox();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();

            // Labels & TextBoxes
            this.lblFullName.Text = "Full Name:";
            this.lblFullName.Location = new System.Drawing.Point(20, 20);
            this.lblFullName.AutoSize = true;

            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Location = new System.Drawing.Point(110, 17);
            this.txtFullName.Size = new System.Drawing.Size(250, 23);
            this.txtFullName.TabIndex = 0;

            this.lblCourse.Text = "Course:";
            this.lblCourse.Location = new System.Drawing.Point(20, 55);
            this.lblCourse.AutoSize = true;

            this.txtCourse.Name = "txtCourse";
            this.txtCourse.Location = new System.Drawing.Point(110, 52);
            this.txtCourse.Size = new System.Drawing.Size(120, 23);
            this.txtCourse.TabIndex = 1;

            this.lblYearLevel.Text = "Year Level:";
            this.lblYearLevel.Location = new System.Drawing.Point(20, 90);
            this.lblYearLevel.AutoSize = true;

            this.txtYearLevel.Name = "txtYearLevel";
            this.txtYearLevel.Location = new System.Drawing.Point(110, 87);
            this.txtYearLevel.Size = new System.Drawing.Size(60, 23);
            this.txtYearLevel.TabIndex = 2;

            // Buttons
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Text = "Add";
            this.btnAdd.Location = new System.Drawing.Point(20, 130);
            this.btnAdd.Size = new System.Drawing.Size(85, 30);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Location = new System.Drawing.Point(115, 130);
            this.btnUpdate.Size = new System.Drawing.Size(85, 30);
            this.btnUpdate.TabIndex = 4;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Text = "Delete";
            this.btnDelete.Location = new System.Drawing.Point(210, 130);
            this.btnDelete.Size = new System.Drawing.Size(85, 30);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnClear.Name = "btnClear";
            this.btnClear.Text = "Clear";
            this.btnClear.Location = new System.Drawing.Point(305, 130);
            this.btnClear.Size = new System.Drawing.Size(85, 30);
            this.btnClear.TabIndex = 6;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // DataGridView
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.Location = new System.Drawing.Point(20, 175);
            this.dgvStudents.Size = new System.Drawing.Size(540, 220);
            this.dgvStudents.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.MultiSelect = false;
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.TabIndex = 7;
            this.dgvStudents.SelectionChanged += new System.EventHandler(this.dgvStudents_SelectionChanged);

            // Status Label
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Ready";
            this.lblStatus.Location = new System.Drawing.Point(20, 410);
            this.lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblStatus.AutoSize = true;

            // MainForm
            this.Text = "Student Registry System";
            this.ClientSize = new System.Drawing.Size(580, 440);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblFullName, this.txtFullName,
                this.lblCourse, this.txtCourse,
                this.lblYearLevel, this.txtYearLevel,
                this.btnAdd, this.btnUpdate, this.btnDelete, this.btnClear,
                this.dgvStudents, this.lblStatus
            });
            this.Load += new System.EventHandler(this.MainForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}