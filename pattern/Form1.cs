using DataAccessLayer;
using Microsoft.EntityFrameworkCore.Metadata;
using Model;
using Ninject;

namespace pattern
{
    public partial class Form1 : Form
    {
        private readonly Logic _logic;
        private int employeeIndex;

        public Form1()
        {
            InitializeComponent();
            InitializeListView();

            IKernel kernel = new StandardKernel(new ConfigModule());
            _logic = kernel.Get<Logic>();

            ButtonScienceDegree.Visible = false;
            ButtonCertficate.Visible = false;
            ButtonChangeBank.Visible = false;

            UpdateView();
        }

        private void ButtonCreateEmployee_Click(object sender, EventArgs e)
        {
            string profession = (string)EmployeeCategoryComboBox.SelectedItem;
            if (profession == null)
            {
                MessageBox.Show("Сначала выберите профессию");
                return;
            }
            string name = EmployeeNameTextBox.Text;
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Имя не может быть пустым:");
                return;
            }
            string bankservstring = (string)EmplyeeBankComboBox.SelectedItem;
            if (bankservstring == null)
            {
                MessageBox.Show("Сначала выберите банк");
                return;
            }

            _logic.AddEmployee(name, (double)EmployeeBaseSalaryNumeric.Value, profession, bankservstring);
            UpdateView();
            MessageBox.Show("Работник успешно добавлен!");
        }

        private void InitializeListView()
        {
            listView1.MultiSelect = false;
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Columns.Clear();
            listView1.Columns.Add("id", 30);
            listView1.Columns.Add("Имя", 90);
            listView1.Columns.Add("Итоговая ЗП", 90);
            listView1.Columns.Add("Банк", 100);
            listView1.Columns.Add("Профессия и др.", 3000);
        }

        private void UpdateView()
        {
            listView1.Items.Clear();
            var employees = _logic.GetAllEmployees();
            for (int i = 0; i < employees.Count; i++)
            {
                var emp = employees[i];
                var item = new ListViewItem(emp.ID.ToString())
                {
                    Tag = emp.ID
                };
                item.SubItems.Add(emp.Name);
                item.SubItems.Add(emp.CalculateSalary().ToString());
                item.SubItems.Add(emp.BankService.Name);
                item.SubItems.Add(emp.GetInfo());
                listView1.Items.Add(item);
            }
            if (employees.Count > 0 && employeeIndex >= 0 && employeeIndex < employees.Count)
                richTextBox1.Text = employees[employeeIndex].GetInfo();
        }

        private void ButtonScienceDegree_Click(object sender, EventArgs e)
        {
            string themeOfDissertation = DissertationTitleTextBox.Text;
            int yearOfDissertation = (int)DissertationYaerNumeric.Value;
            string scienceField = ScienceTextBox.Text;
            if (string.IsNullOrWhiteSpace(themeOfDissertation) || string.IsNullOrWhiteSpace(scienceField))
            {
                MessageBox.Show("Сначала заполните данные");
                return;
            }
            _logic.AddAcademicDegree(employeeIndex, themeOfDissertation, yearOfDissertation, scienceField);
            UpdateView();
        }

        private void ButtonCertficate_Click(object sender, EventArgs e)
        {
            int yearOfCertificate = (int)YearCertificateNumeric.Value;
            string certificatetitle = CertfifcateTextBox.Text;
            if (string.IsNullOrWhiteSpace(certificatetitle))
            {
                MessageBox.Show("Сначала заполните данные");
                return;
            }
            _logic.AddCertificate(employeeIndex, certificatetitle, yearOfCertificate);
            UpdateView();
        }

        private void ButtonChangeBank_Click(object sender, EventArgs e)
        {
            string bankservstring = (string)BankChangeComboBox.SelectedItem;
            if (bankservstring == null)
            {
                MessageBox.Show("Сначала выберите банк");
                return;
            }
            _logic.ChangeBank(employeeIndex, bankservstring);
            UpdateView();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0 || listView1.SelectedItems[0].Tag == null)
            {
                ButtonScienceDegree.Visible = false;
                ButtonCertficate.Visible = false;
                ButtonChangeBank.Visible = false;
            }
            else
            {
                employeeIndex = (int)listView1.SelectedItems[0].Tag;
                var employees = _logic.GetAllEmployees();
                var employee = employees.FirstOrDefault(x => x.ID == employeeIndex);
                //MessageBox.Show(employee.ToString());
                richTextBox1.Text = employee.GetInfo();
                ButtonScienceDegree.Visible = true;
                ButtonCertficate.Visible = true;
                ButtonChangeBank.Visible = true;
            }
        }
    }
}
