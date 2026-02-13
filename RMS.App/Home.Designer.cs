namespace RMS.App
{
    partial class Home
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
            dataGridViewEquipment = new DataGridView();
            SerialNumber = new DataGridViewTextBoxColumn();
            Model = new DataGridViewTextBoxColumn();
            Category = new DataGridViewTextBoxColumn();
            LoanStatus = new DataGridViewTextBoxColumn();
            Details = new DataGridViewTextBoxColumn();
            buttonAdd = new Button();
            buttonRemove = new Button();
            buttonUpdate = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEquipment).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewEquipment
            // 
            dataGridViewEquipment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dataGridViewEquipment.Columns.AddRange(new DataGridViewColumn[] { SerialNumber, Model, Category, LoanStatus, Details });
            dataGridViewEquipment.Location = new Point(159, 0);
            dataGridViewEquipment.Name = "dataGridViewEquipment";
            dataGridViewEquipment.Size = new Size(641, 450);
            dataGridViewEquipment.TabIndex = 0;
            // 
            // SerialNumber
            // 
            SerialNumber.HeaderText = "Serial Number";
            SerialNumber.Name = "SerialNumber";
            SerialNumber.ReadOnly = true;
            // 
            // Model
            // 
            Model.HeaderText = "Model";
            Model.Name = "Model";
            // 
            // Category
            // 
            Category.HeaderText = "Category";
            Category.Name = "Category";
            // 
            // LoanStatus
            // 
            LoanStatus.HeaderText = "Loan Status";
            LoanStatus.Name = "LoanStatus";
            // 
            // Details
            // 
            Details.HeaderText = "Details";
            Details.Name = "Details";
            Details.ReadOnly = true;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(28, 13);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(105, 42);
            buttonAdd.TabIndex = 1;
            buttonAdd.Tag = "Category";
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonRemove
            // 
            buttonRemove.Location = new Point(28, 61);
            buttonRemove.Name = "buttonRemove";
            buttonRemove.Size = new Size(105, 42);
            buttonRemove.TabIndex = 2;
            buttonRemove.Tag = "Category";
            buttonRemove.Text = "Remove";
            buttonRemove.UseVisualStyleBackColor = true;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(28, 109);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(105, 42);
            buttonUpdate.TabIndex = 3;
            buttonUpdate.Tag = "Category";
            buttonUpdate.Text = "Update";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click_1;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonRemove);
            Controls.Add(buttonAdd);
            Controls.Add(dataGridViewEquipment);
            Name = "Home";
            Text = "RMS";
            ((System.ComponentModel.ISupportInitialize)dataGridViewEquipment).EndInit();
            ResumeLayout(false);
        }

        private void ButtonUpdate_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private DataGridView dataGridViewEquipment;
        private Button buttonAdd;
        private Button buttonRemove;
        private Button buttonUpdate;
        private DataGridViewTextBoxColumn SerialNumber;
        private DataGridViewTextBoxColumn Model;
        private DataGridViewTextBoxColumn Category;
        private DataGridViewTextBoxColumn LoanStatus;
        private DataGridViewTextBoxColumn Details;
    }
}
