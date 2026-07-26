using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Januszex.Library;

namespace Januszex.UI
{
    public partial class AddWorkerForm : Form
    {
        SqlDataAccess dane = new SqlDataAccess();
        public AddWorkerForm()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Utworzenie nowego pracownika, logika przycisku Button.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void addWorkerButton_Click(object sender, EventArgs e)
        {
            string imie = nameTextBox.Text;
            string nazwisko = surnameTextBox.Text;
            int wiek = int.Parse(ageTextBox.Text);
            string miasto = cityTextBox.Text;
            string adres = addressTextBox.Text;
            string cellphone = cellphoneTextBox.Text;
            string nationality = nationalityTextBox.Text;
            string employmentType = employmentTypeComboBox.SelectedItem.ToString();
            string IBAN = iBanTextBox.Text;
            decimal BaseSalary = decimal.Parse(baseSalaryTextBox.Text);
            if (string.IsNullOrWhiteSpace(ageTextBox.Text) || (string.IsNullOrWhiteSpace(baseSalaryTextBox.Text) || new string[] { imie, nazwisko, miasto, adres, cellphone, employmentType, IBAN }.Any(string.IsNullOrWhiteSpace)))
            {
                MessageBox.Show("Wprowadź wszystkie dane w miejscu wymagane", "Błąd");
            }
            else
            {
                WorkerModel p = new WorkerModel(); // deklaracja nowego obiektu
                p.Imie = imie;
                p.Nazwisko = nazwisko;
                p.Wiek = wiek;
                p.Miasto = miasto;
                p.Adres = adres;
                p.Narodowość = nationality;
                p.Telefon = cellphone;
                p.TypUmowy = employmentType;
                p.IBAN = IBAN;
                p.StawkaBazowa = BaseSalary;
                dane.DodajPracownika(p);
                MessageBox.Show("Pracownik został dodany do bazy danych", "Sukces");
            }
        }
    }
}
