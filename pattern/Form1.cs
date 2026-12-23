using Shared;
using System;
using System.Windows.Forms;

namespace pattern
{
    public partial class Form1 : Form, IView
    {
        public event Action<EmployeeEventArgs> AddEmployeeClicked;
        public event Action<CertificateEventArgs> AddCertificateClicked;
        public event Action<DegreeEventArgs> AddDegreeClicked;
        public event Action<BankEventArgs> ChangeBankClicked;
        public event Action<EmployeeEventArgs> IndexListChanged;

        public Form1()
        {
            InitializeComponent();
            InitializeListView();

            ButtonScienceDegree.Visible = false;
            ButtonCertficate.Visible = false;
            ButtonChangeBank.Visible = false;
        }

        /// <summary>
        /// Добавляет сотрудника
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
            string bankName = (string)EmplyeeBankComboBox.SelectedItem;
            if (bankName == null)
            {
                MessageBox.Show("Сначала выберите банк");
                return;
            }

            AddEmployeeClicked?.Invoke(new EmployeeEventArgs(name, (double)EmployeeBaseSalaryNumeric.Value, profession, bankName));
        }

        /// <summary>
        /// Инициализирует листвью
        /// </summary>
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

        public void UpdateScreen(List<EmployeeViewDTO> employees)
        {
            listView1.Items.Clear();
            foreach (var emp in employees)
            {
                var item = new ListViewItem(emp.ID.ToString())
                {
                    Tag = emp.ID
                };
                item.SubItems.Add(emp.Name);
                item.SubItems.Add(emp.Salary.ToString());
                item.SubItems.Add(emp.BankName);
                item.SubItems.Add(emp.Info);
                listView1.Items.Add(item);
            }
        }

        public void ShowEmployeeInfo(string info)
        {
            richTextBox1.Text = info;
        }

        /// <summary>
        /// Добавляет ученую степень
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
            AddDegreeClicked?.Invoke(new DegreeEventArgs(themeOfDissertation, yearOfDissertation, scienceField));
        }

        /// <summary>
        /// Добавляет сертификат
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ButtonCertficate_Click(object sender, EventArgs e)
        {
            int yearOfCertificate = (int)YearCertificateNumeric.Value;
            string certificatetitle = CertfifcateTextBox.Text;
            if (string.IsNullOrWhiteSpace(certificatetitle))
            {
                MessageBox.Show("Сначала заполните данные");
                return;
            }
            AddCertificateClicked?.Invoke(new CertificateEventArgs(certificatetitle, yearOfCertificate));
        }
        
        /// <summary>
        /// Меняет банк
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ButtonChangeBank_Click(object sender, EventArgs e)
        {
            string bankName = (string)BankChangeComboBox.SelectedItem;
            if (bankName == null)
            {
                MessageBox.Show("Сначала выберите банк");
                return;
            }
            ChangeBankClicked?.Invoke(new BankEventArgs(bankName));
        }

        /// <summary>
        /// Испускает событие о изменении листвью индекса
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0 || listView1.SelectedItems[0].Tag == null)
            {
                ButtonScienceDegree.Visible = false;
                ButtonCertficate.Visible = false;
                ButtonChangeBank.Visible = false;
                IndexListChanged?.Invoke(new EmployeeEventArgs(-1));
            }
            else
            {
                int id = (int)listView1.SelectedItems[0].Tag;
                IndexListChanged?.Invoke(new EmployeeEventArgs(id));
                ButtonScienceDegree.Visible = true;
                ButtonCertficate.Visible = true;
                ButtonChangeBank.Visible = true;
            }
        }
    }
}