using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public interface IModel
    {
        /// <summary>
        /// событие о изменении модели
        /// </summary>
        public event Action<MainEventArgs> DataChanged;
        /// <summary>
        /// Возвращает список сотрудников
        /// </summary>
        /// <returns>список сотрудников дто</returns>
        public List<EmployeeViewDTO> GetAllEmployees();
        /// <summary>
        /// Изменяет банк для выбранного сотрудника
        /// </summary>
        /// <param name="employeeId">id сотрудника</param>
        /// <param name="bankName">название банка</param>
        public void ChangeBank(int employeeId, string bankName);
        /// <summary>
        /// Добавляет сотрудника
        /// </summary>
        /// <param name="name">имя</param>
        /// <param name="baseSalary">базовая зп</param>
        /// <param name="profession">профессия</param>
        /// <param name="bankName">название банка</param>
        public void AddEmployee(string name, double baseSalary, string profession, string bankName);
        /// <summary>
        /// Добавляет ученую степень к сотруднику
        /// </summary>
        /// <param name="employeeId">id сотрудника</param>
        /// <param name="title">навание диссертации</param>
        /// <param name="year">год</param>
        /// <param name="area">сфера</param>
        public void AddAcademicDegree(int employeeId, string title, int year, string area);
        /// <summary>
        /// Добавляет сертификат по английскому к сотруднику
        /// </summary>
        /// <param name="employeeId">id сотрдуника</param>
        /// <param name="title">название</param>
        /// <param name="year">год</param>
        public void AddCertificate(int employeeId, string title, int year);
    }
}
