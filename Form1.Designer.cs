namespace IdentityProcessor
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            txtName = new TextBox();
            txtID = new TextBox();
            cmbCitizenship = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnValidate = new Button();
            txtSummary = new TextBox();
            label4 = new Label();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            lblValidationResult = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(99, 19);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Please enter your name...";
            txtName.Size = new Size(185, 27);
            txtName.TabIndex = 0;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // txtID
            // 
            txtID.Location = new Point(99, 49);
            txtID.Name = "txtID";
            txtID.PlaceholderText = "Enter Your ID Number...";
            txtID.Size = new Size(185, 27);
            txtID.TabIndex = 1;
            // 
            // cmbCitizenship
            // 
            cmbCitizenship.FormattingEnabled = true;
            cmbCitizenship.Location = new Point(99, 78);
            cmbCitizenship.Name = "cmbCitizenship";
            cmbCitizenship.Size = new Size(185, 28);
            cmbCitizenship.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 22);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 3;
            label1.Text = "Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(66, 52);
            label2.Name = "label2";
            label2.Size = new Size(27, 20);
            label2.TabIndex = 4;
            label2.Text = "ID:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 81);
            label3.Name = "label3";
            label3.Size = new Size(81, 20);
            label3.TabIndex = 5;
            label3.Text = "Citizenship";
            label3.Click += label3_Click;
            // 
            // btnValidate
            // 
            btnValidate.Location = new Point(136, 112);
            btnValidate.Name = "btnValidate";
            btnValidate.Size = new Size(94, 29);
            btnValidate.TabIndex = 6;
            btnValidate.Text = "Validate ID";
            btnValidate.UseVisualStyleBackColor = true;
            btnValidate.Click += btnValidate_Click_1;
            // 
            // txtSummary
            // 
            txtSummary.Location = new Point(13, 190);
            txtSummary.Multiline = true;
            txtSummary.Name = "txtSummary";
            txtSummary.Size = new Size(246, 248);
            txtSummary.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 167);
            label4.Name = "label4";
            label4.Size = new Size(74, 20);
            label4.TabIndex = 8;
            label4.Text = "Summary:";
            // 
            // button1
            // 
            button1.Location = new Point(265, 389);
            button1.Name = "button1";
            button1.Size = new Size(94, 49);
            button1.TabIndex = 9;
            button1.Text = "Generate Profile";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnGenerate_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(390, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(263, 426);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // lblValidationResult
            // 
            lblValidationResult.AutoSize = true;
            lblValidationResult.Location = new Point(183, 144);
            lblValidationResult.Name = "lblValidationResult";
            lblValidationResult.Size = new Size(0, 20);
            lblValidationResult.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(665, 451);
            Controls.Add(lblValidationResult);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(txtSummary);
            Controls.Add(btnValidate);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbCitizenship);
            Controls.Add(txtID);
            Controls.Add(txtName);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private TextBox txtID;
        private ComboBox cmbCitizenship;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnValidate;
        private TextBox txtSummary;
        private Label label4;
        private Button button1;
        private PictureBox pictureBox1;
        private Label lblValidationResult;
    }
}
