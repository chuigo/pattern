using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Shared;

namespace Presenter
{
    public class MainPresenter
    {
        private readonly IModel _model;
        private readonly IView _view;
        private int employeeIndex = -1;
        public MainPresenter(IModel model, IView view)
        {
            _model = model;
            _view = view;
            _model.DataChanged += OnModelDataChanged;
            _view.AddCertificateClicked += OnAddCertificateClicked;
            _view.AddDegreeClicked += OnAddDegreeClicked;
            _view.AddEmployeeClicked += OnAddEmployeeClicked;
            _view.ChangeBankClicked += OnChangeBankClicked;
            _view.IndexListChanged += OnIndexListChanged;
            OnLoad();
        }
        /// <summary>
        /// Обновляет вью при загрузке
        /// </summary>
        public void OnLoad()
        {
            _view.UpdateScreen(_model.GetAllEmployees());
        }
        /// <summary>
        /// Обновляет вью при изменении модели
        /// </summary>
        /// <param name="e">евентаргс из модели</param>
        public void OnModelDataChanged(MainEventArgs e)
        {
            _view.UpdateScreen(e.Employees);
            if (employeeIndex != -1)
            {
                var emp = e.Employees.FirstOrDefault(x => x.ID == employeeIndex);
                if (emp != null)
                    _view.ShowEmployeeInfo(emp.Info);
            }
        }
        /// <summary>
        /// Добавляет сотрудника в модель
        /// </summary>
        /// <param name="e">евентаргс о сотруднике</param>
        public void OnAddEmployeeClicked(EmployeeEventArgs e)
        {
            _model.AddEmployee(e.Name, e.BaseSalary, e.Profession, e.BankName);
        }
        /// <summary>
        /// Добавляет сертификат к сотруднику
        /// </summary>
        /// <param name="e">евентаргс о сертификате</param>
        public void OnAddCertificateClicked(CertificateEventArgs e)
        {
            if (employeeIndex == -1) return;
            _model.AddCertificate(employeeIndex, e.Title, e.Year);
        }
        /// <summary>
        /// Добавляет ученую степень к сотруднику
        /// </summary>
        /// <param name="e">евентаргс об ученой степени</param>
        public void OnAddDegreeClicked(DegreeEventArgs e)
        {
            if (employeeIndex == -1) return;
            _model.AddAcademicDegree(employeeIndex, e.Title, e.Year, e.Area);
        }

        /// <summary>
        /// Изменяет банк у сотрудника
        /// </summary>
        /// <param name="e">евентаргс о банке</param>
        public void OnChangeBankClicked(BankEventArgs e)
        {
            if (employeeIndex == -1) return;
            _model.ChangeBank(employeeIndex, e.BankName);
        }

        /// <summary>
        /// Изменяет employeeindex
        /// </summary>
        /// <param name="e">евентаргс об изменении id</param>
        public void OnIndexListChanged(EmployeeEventArgs e)
        {
            employeeIndex = e.ID;
            if (employeeIndex != -1)
            {
                var employees = _model.GetAllEmployees();
                var emp = employees.FirstOrDefault(x => x.ID == employeeIndex);
                if (emp != null)
                    _view.ShowEmployeeInfo(emp.Info);
            }
        }
    }
}
