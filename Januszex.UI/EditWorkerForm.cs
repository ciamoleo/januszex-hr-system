using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;
using Januszex.Library;

namespace Januszex.UI
{
    public partial class editWorkerForm : Form
    {
        public editWorkerForm()
        {
            InitializeComponent();
        }
        SqlDataAccess dane = new SqlDataAccess(); // deklarowanie nowego obiektu SqlDataAccess

        /// <summary>
        /// Zapętlenie DropBoxu i IdPracownika, by wiedział że np. Adam Kowalski to ID 1, a Barbara Sułkowska to ID 14.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void editWorkerForm_Load(object sender, EventArgs e)
        {
            workerDropBox.DataSource = dane.PobierzPracownikow();
            workerDropBox.DisplayMember = "PelneImie";
            workerDropBox.ValueMember = "IdPracownika";
        }
        /// <summary>
        /// Odczytywanie danych przez TextBoxy,
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void workerDropBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            var pracownik = workerDropBox.SelectedItem as WorkerModel;

            idTextBox.Text = pracownik.IdPracownika.ToString();
            nameTextBox.Text = pracownik.Imie;
            surnameTextBox.Text = pracownik.Nazwisko;
            ageTextBox.Text = pracownik.Wiek.ToString();
            cityTextBox.Text = pracownik.Miasto;
            cellphoneTextBox.Text = pracownik.Telefon;
            addressTextBox.Text = pracownik.Adres;
            nationalityTextBox.Text = pracownik.Narodowość;
            employmentTypeComboBox.SelectedItem = pracownik.TypUmowy;
            iBanTextBox.Text = pracownik.IBAN;
            baseSalaryTextBox.Text = pracownik.StawkaBazowa.ToString();

        }
        /// <summary>
        /// Aktualizacja rekordów w bazie danych, logika przycisku Aktualizuj.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void updateWorkerButton_Click(object sender, EventArgs e)
        {
            int IdPracownika = int.Parse(idTextBox.Text);
            string imie = nameTextBox.Text;
            string nazwisko = surnameTextBox.Text;
            int age = int.Parse(ageTextBox.Text);
            string city = cityTextBox.Text;
            string address = addressTextBox.Text;
            string cellphone = cellphoneTextBox.Text;
            string nationality = nationalityTextBox.Text;
            string employmentType = employmentTypeComboBox.SelectedItem.ToString();
            string iBan = iBanTextBox.Text;
            decimal BaseSalary = decimal.Parse(baseSalaryTextBox.Text);
            if (string.IsNullOrWhiteSpace(ageTextBox.Text) || new string[] { imie, nazwisko, city, address, cellphone, nationality, employmentType, iBan }.Any(string.IsNullOrWhiteSpace))
            {
                MessageBox.Show("Wszystkie Pola muszą być wypełnione.", "Błąd");
                return;
            }
            else
            {
                WorkerModel p = new WorkerModel();
                p.IdPracownika = IdPracownika;
                p.Imie = imie;
                p.Wiek = age;
                p.Nazwisko = nazwisko;
                p.Miasto = city;
                p.Adres = address;
                p.Telefon = cellphone;
                p.Narodowość = nationality;
                p.TypUmowy = employmentType;
                p.IBAN = iBan;
                p.StawkaBazowa = BaseSalary;

                dane.AktualizujPracownika(p);
                int AktualneIdEdytowanego = (int)workerDropBox.SelectedValue;
                workerDropBox.DataSource = dane.PobierzPracownikow(); // zapisuje aktualne ID zapisującego, by DataSource nie tracil zaznaczenia.
                workerDropBox.SelectedValue = AktualneIdEdytowanego;
                MessageBox.Show("Baza danych została pomyślnie zaaktualizowana", "Sukces");
            }
        }

        private void addWorkerLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new AddWorkerForm().ShowDialog();
        }
    }
}
