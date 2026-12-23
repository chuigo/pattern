using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Shared
{
    public interface IView
    {
        /// <summary>
        /// Событие о нажатии кнопки добавить сотрудника
        /// </summary>
        public event Action<EmployeeEventArgs> AddEmployeeClicked;
        /// <summary>
        /// Событие о нажатии кнопки добавить сертификат
        /// </summary>
        public event Action<CertificateEventArgs> AddCertificateClicked;
        /// <summary>
        /// Событие о нажатии кнопки добавить ученую степень
        /// </summary>
        public event Action<DegreeEventArgs> AddDegreeClicked;
        /// <summary>
        /// Событие о нажатии кнопки изменить банк
        /// </summary>
        public event Action<BankEventArgs> ChangeBankClicked;
        /// <summary>
        /// Событие о изменении id сотрудника с которым работаем
        /// </summary>
        public event Action<EmployeeEventArgs> IndexListChanged;
        /// <summary>
        /// Обновляет экран
        /// </summary>
        /// <param name="employees">список сотрудников</param>
        public void UpdateScreen(List<EmployeeViewDTO> employees);
        /// <summary>
        /// Показывает информацию о выбранном сотруднике
        /// </summary>
        /// <param name="info">информация</param>
        public void ShowEmployeeInfo(string info);
    }
}
