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

        public void OnLoad()
        {
            _view.UpdateScreen(_model.GetAllEmployees());
        }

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

        public void OnAddEmployeeClicked(EmployeeEventArgs e)
        {
            _model.AddEmployee(e.Name, e.BaseSalary, e.Profession, e.BankName);
        }

        public void OnAddCertificateClicked(CertificateEventArgs e)
        {
            if (employeeIndex == -1) return;
            _model.AddCertificate(employeeIndex, e.Title, e.Year);
        }

        public void OnAddDegreeClicked(DegreeEventArgs e)
        {
            if (employeeIndex == -1) return;
            _model.AddAcademicDegree(employeeIndex, e.Title, e.Year, e.Area);
        }

        public void OnChangeBankClicked(BankEventArgs e)
        {
            if (employeeIndex == -1) return;
            _model.ChangeBank(employeeIndex, e.BankName);
        }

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
