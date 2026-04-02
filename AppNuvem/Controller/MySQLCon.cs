using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;
using AppNuvemMobile.Models;
using Xamarin.Forms;

namespace AppNuvem.Controller
{
    public class MySQLCon
    {
        static string connString = @"
            server=sql.freedb.tech;
            port=3306;
            database=freedb_senai_db;
            user id=freedb_dj_userdb;
            password=GCqj7dqW8uqXKz!;
            charset=utf8;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connString);
        }

        public static List<RegistroProducao> ListaRegistros()
        {
            MySqlConnection conn = GetConnection();
            List<RegistroProducao> lista = new List<RegistroProducao>();
            string sql = "SELECT * FROM registros_producao";
            MySqlCommand cmd = new MySqlCommand(sql, conn);

            try
            {
                conn.Open();
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    RegistroProducao r = new RegistroProducao
                    {
                        id = reader.GetInt32("id"),
                        maquina_id = reader.GetInt32("maquina_id"),
                        pecas_boas = reader.GetInt32("pecas_boas"),
                        pecas_defeituosas = reader.GetInt32("pecas_defeituosas"),
                        status = reader.GetString("status")
                    };
                    lista.Add(r);
                }
            }
            catch (Exception ex)
            {
                Application.Current.MainPage.DisplayAlert("Erro", $"Ocorreu um erro ao buscar os registros: {ex.Message}", "OK");
            }
            finally { conn.Close(); }

            return lista;
        }

        public static void CriarRegistro(RegistroProducao registro)
        {
            if (!ValidarStatus(registro.status))
            {
                Application.Current.MainPage.DisplayAlert("Erro", "Status deve ser 'Parada' ou 'Operando'", "OK");
                return;
            }

            MySqlConnection conn = GetConnection();
            string sql = @"INSERT INTO registros_producao (maquina_id, pecas_boas, pecas_defeituosas, status) 
                           VALUES (@maquina_id, @pecas_boas, @pecas_defeituosas, @status)";
            MySqlCommand cmd = new MySqlCommand(sql, conn);

            try
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@maquina_id", registro.maquina_id);
                cmd.Parameters.AddWithValue("@pecas_boas", registro.pecas_boas);
                cmd.Parameters.AddWithValue("@pecas_defeituosas", registro.pecas_defeituosas);
                cmd.Parameters.AddWithValue("@status", registro.status);

                cmd.ExecuteNonQuery();
                Application.Current.MainPage.DisplayAlert("Sucesso", "Registro criado com sucesso!", "OK");
            }
            catch (MySqlException sqlEx)
            {
                Application.Current.MainPage.DisplayAlert("Erro", $"Erro do SQL: {sqlEx.Message}", "OK");
            }
            catch (Exception ex)
            {
                Application.Current.MainPage.DisplayAlert("Erro", $"Erro ao inserir registro: {ex.Message}", "OK");
            }
            finally { conn.Close(); }
        }

        public static void AtualizarRegistro(RegistroProducao registro)
        {
            if (!ValidarStatus(registro.status))
            {
                Application.Current.MainPage.DisplayAlert("Erro", "Status deve ser 'Parada' ou 'Operando'", "OK");
                return;
            }

            MySqlConnection conn = GetConnection();
            string sql = @"UPDATE registros_producao 
                           SET maquina_id=@maquina_id, pecas_boas=@pecas_boas, pecas_defeituosas=@pecas_defeituosas, status=@status 
                           WHERE id=@id";
            MySqlCommand cmd = new MySqlCommand(sql, conn);

            try
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@id", registro.id);
                cmd.Parameters.AddWithValue("@maquina_id", registro.maquina_id);
                cmd.Parameters.AddWithValue("@pecas_boas", registro.pecas_boas);
                cmd.Parameters.AddWithValue("@pecas_defeituosas", registro.pecas_defeituosas);
                cmd.Parameters.AddWithValue("@status", registro.status);

                cmd.ExecuteNonQuery();
                Application.Current.MainPage.DisplayAlert("Sucesso", "Registro atualizado com sucesso!", "OK");
            }
            catch (MySqlException sqlEx)
            {
                Application.Current.MainPage.DisplayAlert("Erro", $"Erro do SQL: {sqlEx.Message}", "OK");
            }
            catch (Exception ex)
            {
                Application.Current.MainPage.DisplayAlert("Erro", $"Erro ao atualizar registro: {ex.Message}", "OK");
            }
            finally { conn.Close(); }
        }

        public static void ExcluirRegistro(RegistroProducao registro)
        {
            MySqlConnection conn = GetConnection();
            string sql = "DELETE FROM registros_producao WHERE id=@id";
            MySqlCommand cmd = new MySqlCommand(sql, conn);

            try
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@id", registro.id);
                cmd.ExecuteNonQuery();
                Application.Current.MainPage.DisplayAlert("Sucesso", "Registro excluído com sucesso!", "OK");
            }
            catch (MySqlException sqlEx)
            {
                Application.Current.MainPage.DisplayAlert("Erro", $"Erro do SQL: {sqlEx.Message}", "OK");
            }
            catch (Exception ex)
            {
                Application.Current.MainPage.DisplayAlert("Erro", $"Erro ao excluir registro: {ex.Message}", "OK");
            }
            finally { conn.Close(); }
        }

        private static bool ValidarStatus(string status)
        {
            return status == "Parada" || status == "Operando";
        }
    }
}