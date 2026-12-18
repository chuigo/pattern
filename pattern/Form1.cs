namespace pattern
{
    public partial class Form1 : Form
    {
        private List<Employee> employees;
        private int employeeIndex;
        public Form1()
        {
            InitializeComponent();
            InitializeListView();
            ButtonScienceDegree.Visible = false;
            ButtonCertficate.Visible = false;
            ButtonChangeBank.Visible = false;
            employees = new List<Employee>();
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
            if (name.IsWhiteSpace() || name == null)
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
            IBankService bankService;
            switch (bankservstring)
            {
                case "Сбербанк":
                    bankService = new Sberbank();
                    break;
                case "Газпромбанк":
                    bankService = new Gazprombank();
                    break;
                default:
                    MessageBox.Show("Ошибка");
                    return;
            }

            switch (profession)
            {
                case "Ученый":
                    employees.Add(new Scientist(name, (double)EmployeeBaseSalaryNumeric.Value, bankService));
                    break;

                case "Инженер":
                    employees.Add(new Engineer(name, (double)EmployeeBaseSalaryNumeric.Value, bankService));
                    break;

                case "Менеджер":
                    employees.Add(new Manager(name, (double)EmployeeBaseSalaryNumeric.Value, bankService));
                    break;

                default:
                    MessageBox.Show("Ошибка"); return;
            }
            UpdateView();
            employeeIndex = employees.Count - 1;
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
            for (int i = 0; i < employees.Count; i++)
            {
                var item = new ListViewItem(i.ToString())
                {
                    Tag = i
                };
                item.SubItems.Add(employees[i].Name);
                item.SubItems.Add(employees[i].CalculateSalary().ToString());
                item.SubItems.Add(employees[i].BankService.Name.ToString());
                item.SubItems.Add(employees[i].GetInfo());
                listView1.Items.Add(item);
            }
            richTextBox1.Text = employees[employeeIndex].GetInfo();
        }

        private void ButtonScienceDegree_Click(object sender, EventArgs e)
        {
            string themeOfDissertation = DissertationTitleTextBox.Text;
            int yearOfDissertation = (int)DissertationYaerNumeric.Value;
            string scienceField = ScienceTextBox.Text;
            if (themeOfDissertation == null || scienceField == null)
            {
                MessageBox.Show("Сначала заполните данные");
                return;
            }
            employees[employeeIndex] = new AcademicDegree(employees[employeeIndex],themeOfDissertation, yearOfDissertation, scienceField);
            UpdateView();
        }

        private void ButtonCertficate_Click(object sender, EventArgs e)
        {
            int yearOfCertificate = (int)YearCertificateNumeric.Value;
            string certificatetitle = CertfifcateTextBox.Text;
            if (certificatetitle == null)
            {
                MessageBox.Show("Сначала заполните данные");
                return;
            }
            employees[employeeIndex] = new IntermidiateEnglishCertificate(employees[employeeIndex], certificatetitle, yearOfCertificate);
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
            IBankService bankService;
            switch (bankservstring)
            {
                case "Сбербанк":
                    bankService = new Sberbank();
                    break;
                case "Газпромбанк":
                    bankService = new Gazprombank();
                    break;
                default:
                    MessageBox.Show("Ошибка");
                    return;
            }
            employees[employeeIndex].SetBankService(bankService);
            UpdateView();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count==0 || (int)listView1.SelectedItems[0].Tag == null)
            {
                ButtonScienceDegree.Visible = false;
                ButtonCertficate.Visible = false;
                ButtonChangeBank.Visible = false;
            }
            else
            {
                employeeIndex = (int)listView1.SelectedItems[0].Tag;
                richTextBox1.Text = employees[employeeIndex].GetInfo();
                ButtonScienceDegree.Visible = true;
                ButtonCertficate.Visible = true;
                ButtonChangeBank.Visible = true;
            }
        }
    }
}
