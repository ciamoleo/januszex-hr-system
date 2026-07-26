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
    public partial class SalaryForm : Form
    {
        public SalaryForm()
        {
            InitializeComponent();
        }
        SqlDataAccess dane = new SqlDataAccess();
        private void SalaryForm_Load(object sender, EventArgs e)
        {
            workerDropBox.DataSource = dane.PobierzPracownikow();
            workerDropBox.DisplayMember = "PelneImie";
            workerDropBox.ValueMember = "IdPracownika";
        }
        /// <summary>
        /// Wyświetlanie Stawki Bazowej po wybraniu Pracownika
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void workerDropBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            var pracownik = workerDropBox.SelectedItem as WorkerModel;
            hourlyRateTextBox.Text = pracownik.StawkaBazowa.ToString();
            workedHoursTextBox.Text = "0";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(hourlyRateTextBox.Text) || string.IsNullOrWhiteSpace(workedHoursTextBox.Text))
            {
                return;
            }
            else
            {
                amountToPayTextBox.Text = (decimal.Parse(hourlyRateTextBox.Text) * int.Parse(workedHoursTextBox.Text)).ToString();
            }
        }

        private void addWorkerButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(workedHoursTextBox.Text))
            {
                MessageBox.Show("Proszę wprowadzić przepracowane godziny dla osoby", "Błąd");
            }
            else
            {
                int workedHours = int.Parse(workedHoursTextBox.Text);
                int miesiac = dateTimePicker1.Value.Month;
                int rok = dateTimePicker1.Value.Year;
                decimal basesalary = decimal.Parse(hourlyRateTextBox.Text);
                SalaryModel s = new SalaryModel();
                s.IdPracownika = (int)workerDropBox.SelectedValue;
                s.WymiarGodzin = workedHours;
                s.DataWyplaty = new DateTime(rok, miesiac, 10);
                s.KwotaDoWyplaty = basesalary * s.WymiarGodzin;
                dane.RejestrujPlace(s);
                MessageBox.Show("Poprawnie zarejestrowano wypłatę", "Sukces");
            }
        }
    }
}
