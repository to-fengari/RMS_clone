namespace RMS.App
{
    partial class AddForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxAddSerialNum = new TextBox();
            label1 = new Label();
            label2 = new Label();
            textBoxAddModel = new TextBox();
            label3 = new Label();
            comboBoxCategory = new ComboBox();
            label4 = new Label();
            textBoxStatus = new TextBox();
            button1 = new Button();
            button2 = new Button();
            label5 = new Label();
            textBoxAddDetails = new TextBox();
            SuspendLayout();
            // 
            // textBoxAddSerialNum
            // 
            textBoxAddSerialNum.Location = new Point(100, 12);
            textBoxAddSerialNum.Name = "textBoxAddSerialNum";
            textBoxAddSerialNum.Size = new Size(247, 23);
            textBoxAddSerialNum.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(85, 15);
            label1.TabIndex = 1;
            label1.Text = "Serial Number:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 46);
            label2.Name = "label2";
            label2.Size = new Size(44, 15);
            label2.TabIndex = 2;
            label2.Text = "Model:";
            // 
            // textBoxAddModel
            // 
            textBoxAddModel.Location = new Point(100, 41);
            textBoxAddModel.Name = "textBoxAddModel";
            textBoxAddModel.Size = new Size(247, 23);
            textBoxAddModel.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 74);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 4;
            label3.Text = "Category:";
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.AutoCompleteCustomSource.AddRange(new string[] { "Laptop", "Projector", "Tablet" });
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(100, 71);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(247, 23);
            comboBoxCategory.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 104);
            label4.Name = "label4";
            label4.Size = new Size(42, 15);
            label4.TabIndex = 6;
            label4.Text = "Status:";
            // 
            // textBoxStatus
            // 
            textBoxStatus.Location = new Point(100, 101);
            textBoxStatus.Name = "textBoxStatus";
            textBoxStatus.Size = new Size(247, 23);
            textBoxStatus.TabIndex = 7;
            // 
            // button1
            // 
            button1.Location = new Point(179, 176);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 8;
            button1.Text = "Confirm";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(272, 176);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 9;
            button2.Text = "Cancel";
            button2.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 138);
            label5.Name = "label5";
            label5.Size = new Size(45, 15);
            label5.TabIndex = 10;
            label5.Text = "Details:";
            // 
            // textBoxAddDetails
            // 
            textBoxAddDetails.Location = new Point(100, 130);
            textBoxAddDetails.Name = "textBoxAddDetails";
            textBoxAddDetails.Size = new Size(247, 23);
            textBoxAddDetails.TabIndex = 11;
            // 
            // AddForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 211);
            Controls.Add(textBoxAddDetails);
            Controls.Add(label5);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBoxStatus);
            Controls.Add(label4);
            Controls.Add(comboBoxCategory);
            Controls.Add(label3);
            Controls.Add(textBoxAddModel);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxAddSerialNum);
            Name = "AddForm";
            Text = "Add";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxAddSerialNum;
        private Label label1;
        private Label label2;
        private TextBox textBoxAddModel;
        private Label label3;
        private ComboBox comboBoxCategory;
        private Label label4;
        private TextBox textBoxStatus;
        private Button button1;
        private Button button2;
        private Label label5;
        private TextBox textBoxAddDetails;
    }
}