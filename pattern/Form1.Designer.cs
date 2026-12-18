namespace pattern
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
            listView1 = new ListView();
            groupBox1 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ButtonCreateEmployee = new Button();
            EmplyeeBankComboBox = new ComboBox();
            EmployeeBaseSalaryNumeric = new NumericUpDown();
            EmployeeNameTextBox = new TextBox();
            EmployeeCategoryComboBox = new ComboBox();
            groupBox2 = new GroupBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            ScienceTextBox = new TextBox();
            DissertationTitleTextBox = new TextBox();
            DissertationYaerNumeric = new NumericUpDown();
            ButtonScienceDegree = new Button();
            ButtonCertficate = new Button();
            groupBox3 = new GroupBox();
            label10 = new Label();
            ButtonChangeBank = new Button();
            BankChangeComboBox = new ComboBox();
            groupBox4 = new GroupBox();
            label9 = new Label();
            label8 = new Label();
            YearCertificateNumeric = new NumericUpDown();
            CertfifcateTextBox = new TextBox();
            richTextBox1 = new RichTextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)EmployeeBaseSalaryNumeric).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DissertationYaerNumeric).BeginInit();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)YearCertificateNumeric).BeginInit();
            SuspendLayout();
            // 
            // listView1
            // 
            listView1.Location = new Point(12, 254);
            listView1.MultiSelect = false;
            listView1.Name = "listView1";
            listView1.Size = new Size(788, 188);
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(ButtonCreateEmployee);
            groupBox1.Controls.Add(EmplyeeBankComboBox);
            groupBox1.Controls.Add(EmployeeBaseSalaryNumeric);
            groupBox1.Controls.Add(EmployeeNameTextBox);
            groupBox1.Controls.Add(EmployeeCategoryComboBox);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(141, 236);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Создание сотрудника";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(7, 22);
            label4.Name = "label4";
            label4.Size = new Size(73, 15);
            label4.TabIndex = 8;
            label4.Text = "Профессия:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 68);
            label3.Name = "label3";
            label3.Size = new Size(34, 15);
            label3.TabIndex = 7;
            label3.Text = "Имя:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(7, 112);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 6;
            label2.Text = "Базовая ЗП:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 158);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 5;
            label1.Text = "Банк:";
            // 
            // ButtonCreateEmployee
            // 
            ButtonCreateEmployee.Location = new Point(6, 204);
            ButtonCreateEmployee.Name = "ButtonCreateEmployee";
            ButtonCreateEmployee.Size = new Size(129, 23);
            ButtonCreateEmployee.TabIndex = 4;
            ButtonCreateEmployee.Text = "создать";
            ButtonCreateEmployee.UseVisualStyleBackColor = true;
            ButtonCreateEmployee.Click += ButtonCreateEmployee_Click;
            // 
            // EmplyeeBankComboBox
            // 
            EmplyeeBankComboBox.FormattingEnabled = true;
            EmplyeeBankComboBox.Items.AddRange(new object[] { "Сбербанк", "Газпромбанк" });
            EmplyeeBankComboBox.Location = new Point(6, 175);
            EmplyeeBankComboBox.Name = "EmplyeeBankComboBox";
            EmplyeeBankComboBox.Size = new Size(129, 23);
            EmplyeeBankComboBox.TabIndex = 3;
            // 
            // EmployeeBaseSalaryNumeric
            // 
            EmployeeBaseSalaryNumeric.Location = new Point(6, 130);
            EmployeeBaseSalaryNumeric.Maximum = new decimal(new int[] { 1215752192, 23, 0, 0 });
            EmployeeBaseSalaryNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            EmployeeBaseSalaryNumeric.Name = "EmployeeBaseSalaryNumeric";
            EmployeeBaseSalaryNumeric.Size = new Size(128, 23);
            EmployeeBaseSalaryNumeric.TabIndex = 2;
            EmployeeBaseSalaryNumeric.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // EmployeeNameTextBox
            // 
            EmployeeNameTextBox.Location = new Point(6, 86);
            EmployeeNameTextBox.Name = "EmployeeNameTextBox";
            EmployeeNameTextBox.Size = new Size(129, 23);
            EmployeeNameTextBox.TabIndex = 1;
            // 
            // EmployeeCategoryComboBox
            // 
            EmployeeCategoryComboBox.FormattingEnabled = true;
            EmployeeCategoryComboBox.Items.AddRange(new object[] { "Менеджер", "Ученый", "Инженер" });
            EmployeeCategoryComboBox.Location = new Point(6, 40);
            EmployeeCategoryComboBox.Name = "EmployeeCategoryComboBox";
            EmployeeCategoryComboBox.Size = new Size(129, 23);
            EmployeeCategoryComboBox.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(ScienceTextBox);
            groupBox2.Controls.Add(DissertationTitleTextBox);
            groupBox2.Controls.Add(DissertationYaerNumeric);
            groupBox2.Controls.Add(ButtonScienceDegree);
            groupBox2.Location = new Point(159, 15);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(152, 233);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Добавление ученой степени";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 65);
            label7.Name = "label7";
            label7.Size = new Size(111, 15);
            label7.TabIndex = 6;
            label7.Text = "Тема диссертации:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 109);
            label6.Name = "label6";
            label6.Size = new Size(29, 15);
            label6.TabIndex = 5;
            label6.Text = "Год:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 155);
            label5.Name = "label5";
            label5.Size = new Size(84, 15);
            label5.TabIndex = 4;
            label5.Text = "Область наук:";
            // 
            // ScienceTextBox
            // 
            ScienceTextBox.Location = new Point(6, 172);
            ScienceTextBox.Name = "ScienceTextBox";
            ScienceTextBox.Size = new Size(140, 23);
            ScienceTextBox.TabIndex = 3;
            // 
            // DissertationTitleTextBox
            // 
            DissertationTitleTextBox.Location = new Point(6, 83);
            DissertationTitleTextBox.Name = "DissertationTitleTextBox";
            DissertationTitleTextBox.Size = new Size(140, 23);
            DissertationTitleTextBox.TabIndex = 2;
            // 
            // DissertationYaerNumeric
            // 
            DissertationYaerNumeric.Location = new Point(6, 127);
            DissertationYaerNumeric.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            DissertationYaerNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            DissertationYaerNumeric.Name = "DissertationYaerNumeric";
            DissertationYaerNumeric.Size = new Size(140, 23);
            DissertationYaerNumeric.TabIndex = 1;
            DissertationYaerNumeric.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // ButtonScienceDegree
            // 
            ButtonScienceDegree.Location = new Point(6, 201);
            ButtonScienceDegree.Name = "ButtonScienceDegree";
            ButtonScienceDegree.Size = new Size(140, 23);
            ButtonScienceDegree.TabIndex = 0;
            ButtonScienceDegree.Text = "добавить";
            ButtonScienceDegree.UseVisualStyleBackColor = true;
            ButtonScienceDegree.Click += ButtonScienceDegree_Click;
            // 
            // ButtonCertficate
            // 
            ButtonCertficate.Location = new Point(6, 201);
            ButtonCertficate.Name = "ButtonCertficate";
            ButtonCertficate.Size = new Size(159, 23);
            ButtonCertficate.TabIndex = 1;
            ButtonCertficate.Text = "добавить";
            ButtonCertficate.UseVisualStyleBackColor = true;
            ButtonCertficate.Click += ButtonCertficate_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(ButtonChangeBank);
            groupBox3.Controls.Add(BankChangeComboBox);
            groupBox3.Location = new Point(494, 15);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(138, 233);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Смена банка";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 154);
            label10.Name = "label10";
            label10.Size = new Size(36, 15);
            label10.TabIndex = 2;
            label10.Text = "Банк:";
            // 
            // ButtonChangeBank
            // 
            ButtonChangeBank.Location = new Point(6, 201);
            ButtonChangeBank.Name = "ButtonChangeBank";
            ButtonChangeBank.Size = new Size(126, 23);
            ButtonChangeBank.TabIndex = 1;
            ButtonChangeBank.Text = "сменить";
            ButtonChangeBank.UseVisualStyleBackColor = true;
            ButtonChangeBank.Click += ButtonChangeBank_Click;
            // 
            // BankChangeComboBox
            // 
            BankChangeComboBox.FormattingEnabled = true;
            BankChangeComboBox.Items.AddRange(new object[] { "Сбербанк", "Газпромбанк" });
            BankChangeComboBox.Location = new Point(6, 172);
            BankChangeComboBox.Name = "BankChangeComboBox";
            BankChangeComboBox.Size = new Size(126, 23);
            BankChangeComboBox.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label9);
            groupBox4.Controls.Add(label8);
            groupBox4.Controls.Add(YearCertificateNumeric);
            groupBox4.Controls.Add(CertfifcateTextBox);
            groupBox4.Controls.Add(ButtonCertficate);
            groupBox4.Location = new Point(317, 15);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(171, 233);
            groupBox4.TabIndex = 5;
            groupBox4.TabStop = false;
            groupBox4.Text = "Добавление сертфиката по английскому";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 154);
            label9.Name = "label9";
            label9.Size = new Size(76, 15);
            label9.TabIndex = 5;
            label9.Text = "Сертификат:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 109);
            label8.Name = "label8";
            label8.Size = new Size(29, 15);
            label8.TabIndex = 4;
            label8.Text = "Год:";
            // 
            // YearCertificateNumeric
            // 
            YearCertificateNumeric.Location = new Point(6, 127);
            YearCertificateNumeric.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            YearCertificateNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            YearCertificateNumeric.Name = "YearCertificateNumeric";
            YearCertificateNumeric.Size = new Size(159, 23);
            YearCertificateNumeric.TabIndex = 3;
            YearCertificateNumeric.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // CertfifcateTextBox
            // 
            CertfifcateTextBox.Location = new Point(6, 172);
            CertfifcateTextBox.Name = "CertfifcateTextBox";
            CertfifcateTextBox.Size = new Size(159, 23);
            CertfifcateTextBox.TabIndex = 2;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(638, 12);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ReadOnly = true;
            richTextBox1.Size = new Size(162, 236);
            richTextBox1.TabIndex = 6;
            richTextBox1.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(812, 450);
            Controls.Add(richTextBox1);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(listView1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximumSize = new Size(828, 489);
            MinimumSize = new Size(828, 489);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)EmployeeBaseSalaryNumeric).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DissertationYaerNumeric).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)YearCertificateNumeric).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ListView listView1;
        private GroupBox groupBox1;
        private Button ButtonCreateEmployee;
        private ComboBox EmplyeeBankComboBox;
        private NumericUpDown EmployeeBaseSalaryNumeric;
        private TextBox EmployeeNameTextBox;
        private ComboBox EmployeeCategoryComboBox;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Button ButtonCertficate;
        private Button ButtonScienceDegree;
        private Button ButtonChangeBank;
        private ComboBox BankChangeComboBox;
        private GroupBox groupBox4;
        private NumericUpDown DissertationYaerNumeric;
        private TextBox ScienceTextBox;
        private TextBox DissertationTitleTextBox;
        private NumericUpDown YearCertificateNumeric;
        private TextBox CertfifcateTextBox;
        private Label label2;
        private Label label1;
        private Label label4;
        private Label label3;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label9;
        private Label label8;
        private Label label10;
        private RichTextBox richTextBox1;
    }
}
