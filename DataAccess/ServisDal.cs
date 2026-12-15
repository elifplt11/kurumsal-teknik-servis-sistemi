using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KurumsalTeknikServis.Entities;

namespace KurumsalTeknikServis.DataAccess
{
    public class ServisDal
    {
        private readonly string _connectionString = @"Server=.\SQLEXPRESS;Database=KurumsalTeknikServisDB;Trusted_Connection=True;";

        public DataTable TumCihazlariGetir()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT CihazID, SeriNo, MarkaModel, Kategori, Durum FROM Cihazlar ORDER BY CihazID DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void ArizaKaydiAc(ServisKaydi kayit)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string insertQuery = @"INSERT INTO ServisKayitlari (CihazID, ArizaAciklamasi, KayitTarihi, ServisDurumu) 
                                           VALUES (@CihazID, @ArizaAciklamasi, @KayitTarihi, 'Beklemede')";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@CihazID", kayit.CihazID);
                        cmd.Parameters.AddWithValue("@ArizaAciklamasi", kayit.ArizaAciklamasi);
                        cmd.Parameters.AddWithValue("@KayitTarihi", DateTime.Now);
                        cmd.ExecuteNonQuery();
                    }

                    string updateCihazQuery = "UPDATE Cihazlar SET Durum = 'Serviste' WHERE CihazID = @CihazID";
                    using (SqlCommand cmdUpdate = new SqlCommand(updateCihazQuery, conn, transaction))
                    {
                        cmdUpdate.Parameters.AddWithValue("@CihazID", kayit.CihazID);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void ZimmetAta(int cihazId, int personelId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string zimmetQuery = "INSERT INTO Zimmetler (CihazID, PersonelID, ZimmetTarihi, AktifMi) VALUES (@CihazID, @PersonelID, GETDATE(), 1)";
                    using (SqlCommand cmd = new SqlCommand(zimmetQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@CihazID", cihazId);
                        cmd.Parameters.AddWithValue("@PersonelID", personelId);
                        cmd.ExecuteNonQuery();
                    }

                    string durumQuery = "UPDATE Cihazlar SET Durum = 'Zimmetli' WHERE CihazID = @CihazID";
                    using (SqlCommand cmdDurum = new SqlCommand(durumQuery, conn, transaction))
                    {
                        cmdDurum.Parameters.AddWithValue("@CihazID", cihazId);
                        cmdDurum.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
