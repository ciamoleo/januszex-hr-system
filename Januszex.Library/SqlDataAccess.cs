using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using System.Linq;
using System.Data;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Data.SqlClient;
using System.Runtime.InteropServices;
using System.ComponentModel.Design;
using System.Net.NetworkInformation;

namespace Januszex.Library
{
    public class SqlDataAccess
    {
        private string connectionString = @"Server=localhost;Database=Januszex;Integrated Security=True;TrustServerCertificate=True;";
        public List<WorkerModel> PobierzPracownikow()
        {
            using (IDbConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM PRACOWNICY";

                return connection.Query<WorkerModel>(sql).ToList();
            }
        }
        /// <summary>
        /// Metoda Aktualizacji/Edycji pracownika w bazie danych
        /// </summary>
        /// <param name="p"></param>
        public void AktualizujPracownika(WorkerModel p)
        {
                using (IDbConnection con = new SqlConnection(connectionString))
                {
                    var update = "UPDATE PRACOWNICY SET Imie = @Imie, Nazwisko = @Nazwisko, Miasto = @Miasto, Adres = @Adres, Wiek = @Wiek, Telefon = @Telefon, TypUmowy = @TypUmowy, IBAN = @IBAN, Narodowość = @Narodowość, StawkaBazowa = @StawkaBazowa WHERE IdPracownika = @IdPracownika";
                    con.Execute(update, p);
                }
        }
        /// <summary>
        /// Metoda dodawania pracownika do bazy danych
        /// </summary>
        /// <param name="p"></param>
        public void DodajPracownika(WorkerModel p)
        {
            using (IDbConnection con = new SqlConnection(connectionString))
            {
                var add = "INSERT INTO PRACOWNICY(Imie, Nazwisko, Wiek, Miasto, Adres, Telefon, Narodowość, TypUmowy, IBAN, StawkaBazowa) VALUES (@Imie, @Nazwisko, @Wiek, @Miasto, @Adres, @Telefon, @Narodowość, @TypUmowy, @IBAN, @StawkaBazowa)";
                con.Execute(add, p);
            }
        }
        public void RejestrujPlace(SalaryModel s)
        {
            using (IDbConnection con = new SqlConnection(connectionString))
            {
                con.Execute("dbo.RejestrujWyplate", new
                {
                    s.IdPracownika,
                    s.WymiarGodzin,
                    s.DataWyplaty,
                    s.KwotaDoWyplaty
                }, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
