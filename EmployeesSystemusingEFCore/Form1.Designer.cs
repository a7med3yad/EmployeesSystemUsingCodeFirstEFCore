namespace EmployeesSystemusingEFCore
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btn_Save = new Button();
            btn_Edit = new Button();
            btn_Delete = new Button();
            button4 = new Button();
            tb_Name = new TextBox();
            tb_Search = new TextBox();
            tb_Salary = new TextBox();
            tb_Job = new TextBox();
            cbx_Names = new ComboBox();
            pictureBox = new PictureBox();
            label6 = new Label();
            DataGridView = new DataGridView();
            Enter = new Button();
            btn_Image = new Button();
            lbl_Id = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DataGridView).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(65, 46);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Name";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 400);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 1;
            label2.Text = "Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(65, 112);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 2;
            label3.Text = "Salary";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(65, 79);
            label4.Name = "label4";
            label4.Size = new Size(32, 20);
            label4.TabIndex = 3;
            label4.Text = "Job";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(455, 416);
            label5.Name = "label5";
            label5.Size = new Size(53, 20);
            label5.TabIndex = 4;
            label5.Text = "Search";
            label5.Click += label5_Click;
            // 
            // btn_Save
            // 
            btn_Save.Location = new Point(30, 445);
            btn_Save.Name = "btn_Save";
            btn_Save.Size = new Size(94, 30);
            btn_Save.TabIndex = 5;
            btn_Save.Text = "Save";
            btn_Save.UseVisualStyleBackColor = true;
            btn_Save.Click += btn_Save_Click;
            // 
            // btn_Edit
            // 
            btn_Edit.Location = new Point(136, 445);
            btn_Edit.Name = "btn_Edit";
            btn_Edit.Size = new Size(94, 29);
            btn_Edit.TabIndex = 6;
            btn_Edit.Text = "Edit";
            btn_Edit.UseVisualStyleBackColor = true;
            btn_Edit.Click += btn_Edit_Click;
            // 
            // btn_Delete
            // 
            btn_Delete.Location = new Point(257, 445);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new Size(94, 29);
            btn_Delete.TabIndex = 7;
            btn_Delete.Text = "Delete";
            btn_Delete.UseVisualStyleBackColor = true;
            btn_Delete.Click += btn_Delete_Click;
            // 
            // button4
            // 
            button4.Location = new Point(661, 447);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 8;
            button4.Text = "Show";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // tb_Name
            // 
            tb_Name.Location = new Point(136, 46);
            tb_Name.Name = "tb_Name";
            tb_Name.Size = new Size(215, 27);
            tb_Name.TabIndex = 9;
            tb_Name.TextChanged += textBox1_TextChanged;
            // 
            // tb_Search
            // 
            tb_Search.Location = new Point(455, 448);
            tb_Search.Name = "tb_Search";
            tb_Search.Size = new Size(200, 27);
            tb_Search.TabIndex = 10;
            // 
            // tb_Salary
            // 
            tb_Salary.Location = new Point(136, 112);
            tb_Salary.Name = "tb_Salary";
            tb_Salary.Size = new Size(215, 27);
            tb_Salary.TabIndex = 11;
            // 
            // tb_Job
            // 
            tb_Job.Location = new Point(136, 79);
            tb_Job.Name = "tb_Job";
            tb_Job.Size = new Size(215, 27);
            tb_Job.TabIndex = 12;
            // 
            // cbx_Names
            // 
            cbx_Names.FormattingEnabled = true;
            cbx_Names.Location = new Point(136, 400);
            cbx_Names.Name = "cbx_Names";
            cbx_Names.Size = new Size(215, 28);
            cbx_Names.TabIndex = 13;
            cbx_Names.SelectedIndexChanged += cbx_Names_SelectedIndexChanged;
            // 
            // pictureBox
            // 
            pictureBox.Location = new Point(455, 46);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(330, 329);
            pictureBox.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox.TabIndex = 14;
            pictureBox.TabStop = false;
            pictureBox.Click += pictureBox_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(65, 9);
            label6.Name = "label6";
            label6.Size = new Size(22, 20);
            label6.TabIndex = 15;
            label6.Text = "Id";
            label6.Click += label6_Click;
            // 
            // DataGridView
            // 
            DataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridView.Location = new Point(30, 497);
            DataGridView.Name = "DataGridView";
            DataGridView.RowHeadersWidth = 51;
            DataGridView.Size = new Size(755, 161);
            DataGridView.TabIndex = 16;
            DataGridView.CellContentClick += DataGridView_CellContentClick;
            // 
            // Enter
            // 
            Enter.Location = new Point(257, 161);
            Enter.Name = "Enter";
            Enter.Size = new Size(94, 29);
            Enter.TabIndex = 17;
            Enter.Text = "Enter";
            Enter.UseVisualStyleBackColor = true;
            Enter.Click += Enter_Click;
            // 
            // btn_Image
            // 
            btn_Image.Location = new Point(661, 412);
            btn_Image.Name = "btn_Image";
            btn_Image.Size = new Size(94, 29);
            btn_Image.TabIndex = 18;
            btn_Image.Text = "Add Image";
            btn_Image.UseVisualStyleBackColor = true;
            btn_Image.Click += btn_Image_Click;
            // 
            // lbl_Id
            // 
            lbl_Id.AutoSize = true;
            lbl_Id.Location = new Point(136, 9);
            lbl_Id.Name = "lbl_Id";
            lbl_Id.Size = new Size(33, 20);
            lbl_Id.TabIndex = 19;
            lbl_Id.Text = "........";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(847, 670);
            Controls.Add(lbl_Id);
            Controls.Add(btn_Image);
            Controls.Add(Enter);
            Controls.Add(DataGridView);
            Controls.Add(label6);
            Controls.Add(pictureBox);
            Controls.Add(cbx_Names);
            Controls.Add(tb_Job);
            Controls.Add(tb_Salary);
            Controls.Add(tb_Search);
            Controls.Add(tb_Name);
            Controls.Add(button4);
            Controls.Add(btn_Delete);
            Controls.Add(btn_Edit);
            Controls.Add(btn_Save);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)DataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btn_Save;
        private Button btn_Edit;
        private Button btn_Delete;
        private Button button4;
        private TextBox tb_Name;
        private TextBox tb_Search;
        private TextBox tb_Salary;
        private TextBox tb_Job;
        private ComboBox cbx_Names;
        private PictureBox pictureBox;
        private Label label6;
        private DataGridView DataGridView;
        private Button Enter;
        private Button btn_Image;
        private Label lbl_Id;
    }
}
