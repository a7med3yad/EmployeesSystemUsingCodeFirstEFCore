using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Windows.Forms;
namespace EmployeesSystemusingEFCore
{
    public partial class Form1 : Form
    {
        byte[] photo;
        private ApplicationDbContext context;
        private BindingSource employeeBindingSource = new BindingSource();
        private System.Windows.Forms.Timer refreshTimer;
        private void LoadEmployees()
        {
            if (context != null)
                context.Dispose();

            context = new ApplicationDbContext();

            context.Employees.Where(e => !e.isDeleted).Load();

            employeeBindingSource.DataSource = context.Employees.Local.ToBindingList();
            DataGridView.DataSource = employeeBindingSource;

            cbx_Names.DataSource = employeeBindingSource;
            cbx_Names.DisplayMember = "Name";
            cbx_Names.ValueMember = "Id";
        }
        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            LoadEmployees();
        }
        public Form1()
        {
            InitializeComponent();
            LoadEmployees();
            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 3000; 
            refreshTimer.Tick += RefreshTimer_Tick;
            refreshTimer.Start();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Enter_Click(object sender, EventArgs e)
        {

            using (var context = new ApplicationDbContext())
            {
                string name = tb_Name.Text;
                string job = tb_Job.Text;
                decimal salary = decimal.Parse(tb_Salary.Text);
                byte[] image = photo;

                var employee = new Employee
                {
                    Name = name,
                    Job = job,
                    Salary = salary,
                    Photo = image
                };

                context.Employees.Add(employee);
                context.SaveChanges();
                MessageBox.Show("Employee added successfully!");

            }
        }

        private void btn_Image_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select Image";
                ofd.Filter = "Image Files|*.jbg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pictureBox.Image = Image.FromFile(ofd.FileName);
                    pictureBox.SizeMode = PictureBoxSizeMode.Zoom;

                    using (var ms = new MemoryStream())
                    {
                        pictureBox.Image.Save(ms, pictureBox.Image.RawFormat);
                        photo = ms.ToArray();
                    }
                }


            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            string name = cbx_Names.Text;

            using (var context = new ApplicationDbContext())
            {

                var employee = context.Employees.FirstOrDefault(e => e.Name == name);


                if (employee != null)
                {
                    if (MessageBox.Show("Do you Want To Update Name ?", "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string newName = Microsoft.VisualBasic.Interaction.InputBox("Enter new Name : ", "Update Name", employee.Name);
                        if (string.IsNullOrEmpty(newName))
                        {
                            employee.Name = newName;
                        }
                    }

                    if (MessageBox.Show("Do you Want To Update Job ?", "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string newJob = Microsoft.VisualBasic.Interaction.InputBox("Enter new Job Title : ", "Update Job", employee.Job);
                        if (string.IsNullOrEmpty(newJob))
                        {
                            employee.Job = newJob;
                        }

                    }

                    if (MessageBox.Show("Do you Want To Update Salary ?", "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string newSalarystr = Microsoft.VisualBasic.Interaction.InputBox("Enter new Salary : ", "Update Salary", employee.Salary.ToString());
                        if (decimal.TryParse(newSalarystr, out decimal newSalary))
                        {
                            employee.Salary = newSalary;
                        }
                    }


                    if (MessageBox.Show("Do you Want To Update Photo ?", "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        using (OpenFileDialog ofd = new OpenFileDialog())
                        {
                            ofd.Title = "Select new Photo";
                            ofd.Filter = "Images Files|*.jpg;*.jpeg;*.png;*.bmp";
                            if (ofd.ShowDialog() == DialogResult.OK)
                            {
                                pictureBox.Image = Image.FromFile(ofd.FileName);
                                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                                using (var ms = new MemoryStream())
                                {
                                    pictureBox.Image.Save(ms, pictureBox.Image.RawFormat);

                                    employee.Photo = ms.ToArray();
                                }

                            }
                        }

                    }
                    context.SaveChanges();
                    MessageBox.Show("Employee updated successfully!");
                }
                else MessageBox.Show("Employee not found!");
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {

            string name = cbx_Names.Text;
            using (var context = new ApplicationDbContext())
            {
                var employee = context.Employees.FirstOrDefault(e => e.Name == name);
                if (employee != null)
                {
                    employee.isDeleted = true;
                    context.SaveChanges();
                    MessageBox.Show("Employee deleted successfully!");
                }
                else MessageBox.Show("Employee not Found!");
            }

        }

        private void cbx_Names_SelectedIndexChanged(object sender, EventArgs e)
        {
            using (var context = new ApplicationDbContext())
            {
                string name = cbx_Names.Text;

                var employee = context.Employees
                                      .FirstOrDefault(e => e.Name == name);

                if (employee != null && employee.Photo != null)
                {
                    using (var ms = new MemoryStream(employee.Photo))
                    {
                        pictureBox.Image = Image.FromStream(ms);
                        pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    lbl_Id.Text = employee.Id.ToString();
                }
                else
                {
                    pictureBox.Image = null;
                }
            }
        }


        private void pictureBox_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string name = tb_Search.Text;
            using (var context = new ApplicationDbContext())
            {
                var employee = context.Employees.FirstOrDefault(e => e.Name == name);
                if (employee != null)
                {
                    lbl_Id.Text = employee.Id.ToString();
                    tb_Name.Text = employee.Name;
                    tb_Job.Text = employee.Job;
                    tb_Salary.Text = employee.Salary.ToString();

                    if (employee.Photo != null)
                    {
                        using (var ms = new MemoryStream(employee.Photo))
                        {
                            pictureBox.Image = Image.FromStream(ms);
                            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                    }
                    else MessageBox.Show("Image not found!");

                }
                else MessageBox.Show("Employee not Found!");
            }

        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            tb_Name.Clear();
            tb_Job.Clear();
            tb_Salary.Clear();

            if (pictureBox.Image != null)
            {
                pictureBox.Image.Dispose();
                pictureBox.Image = null;
            }

            lbl_Id.Text = string.Empty;
            tb_Name.Focus();
        }

        private void DataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }
    }
}
