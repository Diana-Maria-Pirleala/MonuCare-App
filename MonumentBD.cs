using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Interop;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MonuCare_Aplicatia
{
    internal class MonumentBD
    {
        private string connectionString = "Server=DESKTOP-197AHFD;Database=BazaDeDate_MonuCare;Trusted_Connection=True;";

        public Utilizator GetUtilizator(int IdUtilizator)
        {
            Utilizator utilizator = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT U.IdUtilizator, U.NumeUtilizator, U.EmailUtilizator, U.ParolaUtilizator, U.NumarTelefon, U.TipUtilizator, 
                                    TU.IdTipUtilizator, TU.DenumireTipUtilizator
                                    FROM Utilizator U
                                    JOIN TipUtilizator TU ON U.TipUtilizator = TU.IdTipUtilizator
                                    WHERE IdUtilizator = @IdUtilizator";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            utilizator = new Utilizator(
                                Convert.ToInt32(reader["IdUtilizator"]),
                                reader["NumeUtilizator"].ToString(),
                                reader["EmailUtilizator"].ToString(),
                                reader["ParolaUtilizator"].ToString(),
                                reader["NumarTelefon"].ToString(),
                                new TipUtilizator(
                                    Convert.ToInt32(reader["IdTipUtilizator"]),
                                    reader["DenumireTipUtilizator"].ToString()
                                )
                           );
                        }
                    }
                }
                return utilizator;
            }
        }

        public void ActualizeazaDateUtilizator(Utilizator utilizator)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"UPDATE Utilizator
                                        SET NumeUtilizator = @NumeUtilizator,
                                        EmailUtilizator = @EmailUtilizator,
                                        ParolaUtilizator = @ParolaUtilizator,
                                        NumarTelefon = @NumarTelefon,
                                        TipUtilizator = @TipUtilizator
                                        WHERE IdUtilizator = @IdUtilizator";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdUtilizator", utilizator.IdUtilizator);
                    cmd.Parameters.AddWithValue("@NumeUtilizator", utilizator.NumeUtilizator);
                    cmd.Parameters.AddWithValue("@EmailUtilizator", utilizator.EmailUtilizator);
                    cmd.Parameters.AddWithValue("@ParolaUtilizator", utilizator.ParolaUtilizator);
                    cmd.Parameters.AddWithValue("@NumarTelefon", utilizator.NumarTelefon);
                    cmd.Parameters.AddWithValue("@TipUtilizator", utilizator.TipUtilizator.IdTipUtilizator);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public Monument GetMonumentID(int IdMonument)
        {
            Monument monument = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT M.IdMonument, M.DenumireMonument, M.DescriereMonument, M.Suprafata, M.TipulMonumentului, M.SituatieActuala, 
                                       M.PotentialTuristic, M.IdStrada, M.NumarStrada, S.DenumireStrada, L.DenumireLocalitate, R.DenumireRegiune, T.IdTipMonument, T.DenumireTipMonument,
                                       R.IdRegiune, L.IdLocalitate, S.IdStrada
                                       FROM Monument M
                                       JOIN Strada S ON M.IdStrada = S.IdStrada
                                       JOIN TipMonument T ON M.TipulMonumentului = T.IdTipMonument
                                       JOIN Localitate L ON S.IdLocalitate = L.IdLocalitate
                                       JOIN Regiune R ON L.IdRegiune = R.IdRegiune
                                       WHERE M.IdMonument = @IdMonument AND 
                                             M.EstePostata = 0";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdMonument", IdMonument);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Regiune regiune = new Regiune(
                                  Convert.ToInt32(reader["IdRegiune"]),
                                  reader["DenumireRegiune"].ToString()
                            );

                            Localitate localitate = new Localitate(
                                       Convert.ToInt32(reader["IdLocalitate"]),
                                       reader["DenumireLocalitate"].ToString(),
                                       regiune
                            );

                            Strada strada = new Strada(
                                    Convert.ToInt32(reader["IdStrada"]),
                                    reader["DenumireStrada"].ToString(),
                                    localitate
                            );

                            TipMonument tipMonument = new TipMonument(
                                        Convert.ToInt32(reader["IdTipMonument"]),
                                        reader["DenumireTipMonument"].ToString()
                            );

                            monument = new Monument
                            {
                                IdMonument = Convert.ToInt32(reader["IdMonument"]),
                                DenumireMonument = reader["DenumireMonument"].ToString(),
                                DescriereMonument = reader["DescriereMonument"].ToString(),
                                Suprafata = Convert.ToSingle(reader["Suprafata"]),
                                TipMonument = tipMonument,
                                SituatieActuala = Convert.ToInt32(reader["SituatieActuala"]),
                                PotentialTuristic = Convert.ToInt32(reader["PotentialTuristic"]),
                                NumarStrada = Convert.ToInt32(reader["NumarStrada"]),
                                Strada = strada,
                                Localitate = localitate,
                                Regiune = regiune,

                                Imagini = GetImaginiMonument(IdMonument),
                                Recenzii = GetRecenziiMonument(IdMonument)
                            };
                        }
                    }
                }
            }
            return monument;
        }

        public async Task<List<Monument>> GetMonumenteLatLongPotential()
        {
            var dateMonument = new List<Monument>();

            string interogare = @"SELECT DenumireMonument, Latitudine, Longitudine, PotentialTuristic 
                                  FROM Monument 
                                  WHERE Latitudine IS NOT NULL AND 
                                        Longitudine IS NOT NULL";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand(interogare, conn))
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        dateMonument.Add(new Monument
                        {
                            DenumireMonument = reader.GetString(0),
                            Latitudine = reader.GetDouble(1),
                            Longitudine = reader.GetDouble(2),
                            PotentialTuristic = reader.GetInt32(3)
                        });
                    }
                }
            }
            return dateMonument;
        }

        public List<Monument> GetMonumenteRecomandari(int idUtilizator)
        {
            List<Monument> monumente = new List<Monument>();

            string interogare = @"SELECT DISTINCT 
                                    M.IdMonument, M.DenumireMonument, M.DescriereMonument, M.Suprafata,
                                    M.TipulMonumentului, M.SituatieActuala, M.PotentialTuristic, M.IdStrada, M.NumarStrada,
                                    M.DataPostare, M.EstePostata, M.Latitudine, M.Longitudine, R.IdRegiune, R.DenumireRegiune, 
                                    L.IdLocalitate, L.DenumireLocalitate, S.IdStrada, S.DenumireStrada, 
                                    T.IdTipMonument, T.DenumireTipMonument,
                                    1 AS EsteRecomandat
                                 FROM Monument M
                                 JOIN Strada S ON M.IdStrada = S.IdStrada
                                 JOIN Localitate L ON S.IdLocalitate = L.IdLocalitate
                                 JOIN Regiune R ON L.IdRegiune = R.IdRegiune
                                 JOIN TipMonument T ON M.TipulMonumentului = T.IdTipMonument
                                 WHERE (
                                        M.TipulMonumentului IN (
                                            SELECT TOP 3 M2.TipulMonumentului
                                            FROM IstoriculNavigarilor I
                                            JOIN Monument M2 ON I.IdMonument = M2.IdMonument
                                            WHERE I.IdUtilizator = @IdUtilizator 
                                            GROUP BY M2.TipulMonumentului
                                            ORDER BY COUNT(*) DESC)
                                    ) AND M.EstePostata = 0

                                UNION

                                SELECT M.IdMonument, M.DenumireMonument, M.DescriereMonument, M.Suprafata,
                                    M.TipulMonumentului, M.SituatieActuala, M.PotentialTuristic, M.IdStrada, M.NumarStrada,
                                    M.DataPostare, M.EstePostata, M.Latitudine, M.Longitudine, R.IdRegiune, R.DenumireRegiune,
                                    L.IdLocalitate, L.DenumireLocalitate, S.IdStrada, S.DenumireStrada, 
                                    T.IdTipMonument, T.DenumireTipMonument,
                                    0 AS EsteRecomandat
                                FROM Monument M
                                JOIN Strada S ON M.IdStrada = S.IdStrada
                                JOIN Localitate L ON S.IdLocalitate = L.IdLocalitate
                                JOIN Regiune R ON L.IdRegiune = R.IdRegiune
                                JOIN TipMonument T ON M.TipulMonumentului = T.IdTipMonument
                                WHERE M.EstePostata = 0
                                    AND M.IdMonument NOT IN (
                                        SELECT M2.IdMonument
                                        FROM Monument M2
                                        WHERE M2.TipulMonumentului IN (
                                            SELECT TOP 3 M3.TipulMonumentului
                                            FROM IstoriculNavigarilor I
                                            JOIN Monument M3 ON I.IdMonument = M3.IdMonument
                                            WHERE I.IdUtilizator = @IdUtilizator 
                                            GROUP BY M3.TipulMonumentului
                                            ORDER BY COUNT(*) DESC)
                                    )
                                ORDER BY EsteRecomandat DESC, M.DataPostare DESC";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdUtilizator", idUtilizator);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int IdMonument = Convert.ToInt32(reader["IdMonument"]);
                            string DenumireMonument = reader["DenumireMonument"].ToString();
                            string DescriereMonument = reader["DescriereMonument"].ToString();
                            float Suprafata = Convert.ToSingle(reader["Suprafata"]);
                            int SituatieActuala = Convert.ToInt32(reader["SituatieActuala"]);
                            int PotentialTuristic = Convert.ToInt32(reader["PotentialTuristic"]);
                            int NumarStrada = Convert.ToInt32(reader["NumarStrada"]);

                            string DenumireRegiune = reader["DenumireRegiune"].ToString();
                            Regiune regiune = new Regiune(0, DenumireRegiune);

                            string DenumireLocalitate = reader["DenumireLocalitate"].ToString();
                            Localitate localitate = new Localitate(0, DenumireLocalitate, regiune);

                            string DenumireStrada = reader["DenumireStrada"].ToString();
                            Strada strada = new Strada(0, DenumireStrada, localitate);

                            int idTipMonument = Convert.ToInt32(reader["IdTipMonument"]);
                            string DenumireTipMonument = reader["DenumireTipMonument"].ToString();
                            TipMonument tipMonument = new TipMonument(idTipMonument, DenumireTipMonument);

                            List<Imagine> imagini = GetImaginiMonument(IdMonument);
                            List<Recenzie> recenzii = GetRecenziiMonument(IdMonument);

                            Monument monument = new Monument
                            {
                                IdMonument = IdMonument,
                                DenumireMonument = DenumireMonument,
                                DescriereMonument = DescriereMonument,
                                Suprafata = Suprafata,
                                TipMonument = tipMonument,
                                SituatieActuala = SituatieActuala,
                                PotentialTuristic = PotentialTuristic,
                                NumarStrada = NumarStrada,
                                Strada = strada,
                                Localitate = localitate,
                                Regiune = regiune,
                                Imagini = imagini,
                                Recenzii = recenzii
                            };
                            monumente.Add(monument);
                        }
                    }
                }
            }
            return monumente;
        }

        public List<Monument> GetToateMonumente(List<int> tipuriMonumente = null)
        {
            List<Monument> monumente = new List<Monument>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT M.IdMonument, M.DenumireMonument, M.DescriereMonument, M.Suprafata, M.TipulMonumentului, M.SituatieActuala, 
                                        M.PotentialTuristic, M.IdStrada, M.NumarStrada, S.DenumireStrada, L.DenumireLocalitate, R.DenumireRegiune, 
                                        T.DenumireTipMonument, T.IdTipMonument
                                      FROM Monument M
                                      JOIN Strada S ON M.IdStrada = S.IdStrada
                                      JOIN TipMonument T ON M.TipulMonumentului = T.IdTipMonument
                                      JOIN Localitate L ON S.IdLocalitate = L.IdLocalitate
                                      JOIN Regiune R ON L.IdRegiune = R.IdRegiune
                                      WHERE M.EstePostata = 0";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int IdMonument = Convert.ToInt32(reader["IdMonument"]);
                            string DenumireMonument = reader["DenumireMonument"].ToString();
                            string DescriereMonument = reader["DescriereMonument"].ToString();
                            float Suprafata = Convert.ToSingle(reader["Suprafata"]);
                            int SituatieActuala = Convert.ToInt32(reader["SituatieActuala"]);
                            int PotentialTuristic = Convert.ToInt32(reader["PotentialTuristic"]);
                            int NumarStrada = Convert.ToInt32(reader["NumarStrada"]);

                            string DenumireRegiune = reader["DenumireRegiune"].ToString();
                            Regiune regiune = new Regiune(0, DenumireRegiune);

                            string DenumireLocalitate = reader["DenumireLocalitate"].ToString();
                            Localitate localitate = new Localitate(0, DenumireLocalitate, regiune);

                            string DenumireStrada = reader["DenumireStrada"].ToString();
                            Strada strada = new Strada(0, DenumireStrada, localitate);

                            int idTipMonument = Convert.ToInt32(reader["IdTipMonument"]);
                            string DenumireTipMonument = reader["DenumireTipMonument"].ToString();
                            TipMonument tipMonument = new TipMonument(idTipMonument, DenumireTipMonument);

                            List<Imagine> imagini = GetImaginiMonument(IdMonument);
                            List<Recenzie> recenzii = GetRecenziiMonument(IdMonument);

                            Monument monument = new Monument
                            {
                                IdMonument = IdMonument,
                                DenumireMonument = DenumireMonument,
                                DescriereMonument = DescriereMonument,
                                Suprafata = Suprafata,
                                TipMonument = tipMonument,
                                SituatieActuala = SituatieActuala,
                                PotentialTuristic = PotentialTuristic,
                                NumarStrada = NumarStrada,
                                Strada = strada,
                                Localitate = localitate,
                                Regiune = regiune,
                                Imagini = imagini,
                                Recenzii = recenzii
                            };
                            monumente.Add(monument);
                        }
                    }
                }
            }
            return monumente;
        }

        public List<TipMonument> GetToateTipurileDeMonument()
        {
            List<TipMonument> listaTipuriMonumente = new List<TipMonument>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT IdTipMonument, DenumireTipMonument 
                                      FROM TipMonument";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        listaTipuriMonumente.Add(new TipMonument
                        {
                            IdTipMonument = reader.GetInt32(0),
                            DenumireTipMonument = reader.GetString(1)
                        });
                    }
                }
            }
            return listaTipuriMonumente;
        }

        public List<Strada> GetToateStrazile()
        {
            List<Strada> listaStrazi = new List<Strada>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT IdStrada, DenumireStrada
                                      FROM Strada";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        listaStrazi.Add(new Strada
                        {
                            IdStrada = reader.GetInt32(0),
                            DenumireStrada = reader.GetString(1)
                        });
                    }
                }
            }
            return listaStrazi;
        }

        public List<Localitate> GetToateLocalitatile()
        {
            List<Localitate> listaLocalitati = new List<Localitate>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT IdLocalitate, DenumireLocalitate
                                      FROM Localitate";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        listaLocalitati.Add(new Localitate
                        {
                            IdLocalitate = reader.GetInt32(0),
                            DenumireLocalitate = reader.GetString(1)
                        });
                    }
                }
            }
            return listaLocalitati;
        }

        public List<Regiune> GetToateRegiunile()
        {
            List<Regiune> lista = new List<Regiune>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT IdRegiune, DenumireRegiune
                                      FROM Regiune";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Regiune
                        {
                            IdRegiune = reader.GetInt32(0),
                            DenumireRegiune = reader.GetString(1)
                        });
                    }
                }
            }
            return lista;
        }

        public List<Tag> GetToateTagurile()
        {
            List<Tag> listaTaguri = new List<Tag>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT IdTag, DenumireTag, DescriereTag 
                                      FROM Tag";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        listaTaguri.Add(new Tag
                        {
                            IdTag = Convert.ToInt32(reader["IdTag"]),
                            DenumireTag = reader["DenumireTag"].ToString(),
                            DescriereTag = reader["DescriereTag"].ToString()
                        });
                    }
                }
            }
            return listaTaguri;
        }

        public int CalculeazaSiActualizeazaScorTuristic(int idMonument)
        {
            int scor = 1;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("ActualizeazaPotentialTuristic", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdMonument", idMonument);

                con.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    scor = Convert.ToInt32(result);
                }
            }
            return scor;
        }

        public List<Monument> GetMonumentTag(string numeTag)
        {
            List<Monument> monumente = new List<Monument>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT M.IdMonument, M.DenumireMonument, M.DescriereMonument, M.Suprafata, M.TipulMonumentului, 
                                        M.SituatieActuala, M.PotentialTuristic, M.IdStrada, M.NumarStrada, S.DenumireStrada, 
                                        L.DenumireLocalitate, R.DenumireRegiune, T.DenumireTipMonument
                                    FROM Monument M
                                    JOIN Strada S ON M.IdStrada = S.IdStrada
                                    JOIN TipMonument T ON M.TipulMonumentului = T.IdTipMonument
                                    JOIN Localitate L ON S.IdLocalitate = L.IdLocalitate
                                    JOIN Regiune R ON L.IdRegiune = R.IdRegiune
                                    JOIN TagAsociat TA ON M.IdMonument = TA.IdMonument
                                    JOIN Tag TG ON TA.IdTag = TG.IdTag
                                    WHERE TG.DenumireTag = @DenumireTag AND 
                                          M.EstePostata = 0";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@DenumireTag", numeTag);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int IdMonument = Convert.ToInt32(reader["IdMonument"]);
                            string DenumireMonument = reader["DenumireMonument"].ToString();
                            string DescriereMonument = reader["DescriereMonument"].ToString();
                            float Suprafata = Convert.ToSingle(reader["Suprafata"]);
                            int SituatieActuala = Convert.ToInt32(reader["SituatieActuala"]);
                            int PotentialTuristic = Convert.ToInt32(reader["PotentialTuristic"]);
                            int NumarStrada = Convert.ToInt32(reader["NumarStrada"]);

                            string DenumireRegiune = reader["DenumireRegiune"].ToString();
                            Regiune regiune = new Regiune(0, DenumireRegiune);

                            string DenumireLocalitate = reader["DenumireLocalitate"].ToString();
                            Localitate localitate = new Localitate(0, DenumireLocalitate, regiune);

                            string DenumireStrada = reader["DenumireStrada"].ToString();
                            Strada strada = new Strada(0, DenumireStrada, localitate);

                            string DenumireTipMonument = reader["DenumireTipMonument"].ToString();
                            TipMonument tipMonument = new TipMonument(0, DenumireTipMonument);

                            List<Imagine> imagini = GetImaginiMonument(IdMonument);
                            List<Recenzie> recenzii = GetRecenziiMonument(IdMonument);

                            Monument monument = new Monument
                            {
                                IdMonument = IdMonument,
                                DenumireMonument = DenumireMonument,
                                DescriereMonument = DescriereMonument,
                                Suprafata = Suprafata,
                                TipMonument = tipMonument,
                                SituatieActuala = SituatieActuala,
                                PotentialTuristic = PotentialTuristic,
                                NumarStrada = NumarStrada,
                                Strada = strada,
                                Localitate = localitate,
                                Regiune = regiune,
                                Imagini = imagini,
                                Recenzii = recenzii
                            };

                            monumente.Add(monument);
                        }
                    }
                }
            }
            return monumente;
        }

        public List<Tag> GetTaguriMonument(int idMonument)
        {
            List<Tag> taguri = new List<Tag>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string interogare = @"SELECT T.IdTag, T.DenumireTag, T.DescriereTag
                                      FROM TagAsociat TA
                                      JOIN Tag T ON TA.IdTag = T.IdTag
                                      WHERE TA.IdMonument = @IdMonument";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdMonument", idMonument);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Tag tag = new Tag
                            {
                                IdTag = Convert.ToInt32(reader["IdTag"]),
                                DenumireTag = reader["DenumireTag"].ToString(),
                                DescriereTag = reader["DescriereTag"].ToString()
                            };

                            taguri.Add(tag);
                        }
                    }
                }
            }

            return taguri;
        }

        public List<Recenzie> GetRecenziiMonument(int IdMonument)
        {
            List<Recenzie> recenzii = new List<Recenzie>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT R.IdRecenzie, R.IdUtilizator, R.IdMonument, R.NumarNota, R.TextRecenzie, R.DataRecenziei, 
                                        U.NumeUtilizator, TU.DenumireTipUtilizator
                                      FROM Recenzie R
                                      JOIN Utilizator U ON R.IdUtilizator = U.IdUtilizator
                                      JOIN TipUtilizator TU ON TU.IdTipUtilizator = U.TipUtilizator
                                      JOIN Monument M ON R.IdMonument = M.IdMonument
                                      WHERE R.IdMonument = @IdMonument 
                                             AND R.EsteStearsa = 0 
                                             AND M.EstePostata = 0";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdMonument", IdMonument);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int idRecenzie = Convert.ToInt32(reader["IdRecenzie"]); 
                            int idUtilizator = Convert.ToInt32(reader["IdUtilizator"]);
                            int idMonument = Convert.ToInt32(reader["IdMonument"]);
                            int numarNota = Convert.ToInt32(reader["NumarNota"]);
                            string textRecenzie = reader["TextRecenzie"].ToString();
                            DateTime dataRecenziei = (DateTime)reader["DataRecenziei"];

                            string numeUtilizator = reader["NumeUtilizator"].ToString();
                            string denumireTipUtilizator = reader["DenumireTipUtilizator"].ToString();

                            TipUtilizator tipUtilizator = new TipUtilizator(0, denumireTipUtilizator);

                            Utilizator utilizator = new Utilizator
                            {
                                IdUtilizator = idUtilizator,
                                NumeUtilizator = numeUtilizator,
                                TipUtilizator = tipUtilizator
                            };

                            recenzii.Add(new Recenzie(idRecenzie, utilizator, numeUtilizator, idMonument, numarNota, textRecenzie, dataRecenziei, null));
                        }
                    }
                }
            }
            return recenzii;
        }

        public bool AdaugaRecenzieMonument(int idMonument, int idUtilizator, int nota, string text)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string interogare = @"INSERT INTO Recenzie (IdMonument, IdUtilizator, NumarNota, TextRecenzie, DataRecenziei) 
                                      VALUES (@IdMonument, @IdUtilizator, @Nota, @TextRecenzie, @DataRecenziei)";

                SqlCommand cmd = new SqlCommand(interogare, conn);
                cmd.Parameters.AddWithValue("@IdMonument", idMonument);
                cmd.Parameters.AddWithValue("@IdUtilizator", idUtilizator);
                cmd.Parameters.AddWithValue("@Nota", nota);
                cmd.Parameters.AddWithValue("@TextRecenzie", text);
                cmd.Parameters.AddWithValue("@DataRecenziei", DateTime.Now);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public List<Recenzie> GetRecenziiUtilizator(int IdUtilizator)
        {
            List<Recenzie> recenziiUtilizator = new List<Recenzie>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT R.IdRecenzie, R.IdUtilizator, R.IdMonument, R.NumarNota, R.TextRecenzie, R.DataRecenziei, 
                                        M.DenumireMonument,  M.PotentialTuristic, M.SituatieActuala, T.IdTipMonument, T.DenumireTipMonument
                                      FROM Recenzie R
                                      JOIN Monument M ON R.IdMonument = M.IdMonument
                                      JOIN TipMonument T ON M.TipulMonumentului = T.IdTipMonument
                                      WHERE R.IdUtilizator = @IdUtilizator 
                                            AND R.EsteStearsa = 0 
                                            AND M.EstePostata = 0";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Recenzie recenzie = new Recenzie
                            {
                                IdRecenzie = Convert.ToInt32(reader["IdRecenzie"]),
                                IdMonument = Convert.ToInt32(reader["IdMonument"]),
                                NumarNota = Convert.ToInt32(reader["NumarNota"]),
                                TextRecenzie = reader["TextRecenzie"].ToString(),
                                DataRecenziei = Convert.ToDateTime(reader["DataRecenziei"]),

                                Utilizator = new Utilizator
                                {
                                    IdUtilizator = Convert.ToInt32(reader["IdUtilizator"])
                                },

                                Monument = new Monument
                                {
                                    IdMonument = Convert.ToInt32(reader["IdMonument"]),
                                    DenumireMonument = reader["DenumireMonument"].ToString(),
                                    PotentialTuristic = Convert.ToInt32(reader["PotentialTuristic"]),
                                    SituatieActuala = Convert.ToInt32(reader["SituatieActuala"]),
                                    TipMonument = new TipMonument
                                    {
                                        DenumireTipMonument = reader["DenumireTipMonument"].ToString(),
                                    }
                                }
                            };
                            recenziiUtilizator.Add(recenzie);
                        }
                    }
                }
            }
            return recenziiUtilizator;
        }

        public void StergeRecenzie(int IdUtilizator, int IdMonument)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"UPDATE Recenzie 
                                      SET EsteStearsa = 1
                                      WHERE IdMonument = @IdMonument 
                                            AND IdUtilizator = @IdUtilizator";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);
                    cmd.Parameters.AddWithValue("@IdMonument", IdMonument);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Imagine> GetImaginiMonument(int idMonument)
        {
            List<Imagine> imagini = new List<Imagine>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT IdImagine, IdMonument, Denumirefisier
                                      FROM Imagine
                                      WHERE IdMonument = @IdMonument";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdMonument", idMonument);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int IdImagine = Convert.ToInt32(reader["IdImagine"]);
                            Monument monument = new Monument
                            {
                                IdMonument = idMonument
                            };

                            string DenumireFisier = reader["Denumirefisier"].ToString();

                            imagini.Add(new Imagine(IdImagine, monument, DenumireFisier));
                        }
                    }
                }
            }
            return imagini;
        }

        public List<Favorit> GetMonumenteFavorite(int IdUtilizator)
        {
            List<Favorit> monumenteFavorite = new List<Favorit>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string interogare = @"SELECT M.IdMonument, M.DenumireMonument, M.DescriereMonument, M.Suprafata, M.TipulMonumentului, M.SituatieActuala, 
                                        M.PotentialTuristic, M.IdStrada, M.NumarStrada, M.DataPostare, S.DenumireStrada, L.DenumireLocalitate, 
                                        R.DenumireRegiune, T.DenumireTipMonument, T.IdTipMonument, F.DataAdaugare, F.IdFavorit
                                      FROM Monument M
                                      JOIN Favorit F ON M.IdMonument = F.IdMonument
                                      JOIN Strada S ON M.IdStrada = S.IdStrada
                                      JOIN TipMonument T ON M.TipulMonumentului = T.IdTipMonument
                                      JOIN Localitate L ON S.IdLocalitate = L.IdLocalitate
                                      JOIN Regiune R ON L.IdRegiune = R.IdRegiune
                                      WHERE F.IdUtilizator = @IdUtilizator 
                                                AND F.EsteLaFavorite = 0 
                                                AND M.EstePostata = 0
                                       ORDER BY CAST(F.DataAdaugare AS DATETIME) + CAST(F.OraAdaugare AS DATETIME) DESC";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Monument monument = new Monument(
                                Convert.ToInt32(reader["IdMonument"]),
                                reader["DenumireMonument"].ToString(),
                                reader["DescriereMonument"].ToString(),
                                Convert.ToSingle(reader["Suprafata"]),
                                new TipMonument { IdTipMonument = Convert.ToInt32(reader["IdTipMonument"]), DenumireTipMonument = reader["DenumireTipMonument"].ToString() },
                                Convert.ToInt32(reader["SituatieActuala"]),
                                Convert.ToInt32(reader["NumarStrada"]),
                                new Strada { DenumireStrada = reader["DenumireStrada"].ToString() },
                                new Localitate { DenumireLocalitate = reader["DenumireLocalitate"].ToString() },
                                new Regiune { DenumireRegiune = reader["DenumireRegiune"].ToString() },
                                new Utilizator { IdUtilizator = IdUtilizator }, 
                                reader["DataPostare"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["DataPostare"]),
                                new List<Imagine>(),
                                new List<Recenzie>()
                            );

                            monument.Imagini = GetImaginiMonument(monument.IdMonument);
                            monument.Recenzii = GetRecenziiMonument(monument.IdMonument);

                            Favorit favorit = new Favorit(
                                    Convert.ToInt32(reader["IdFavorit"]),
                                    new Utilizator { IdUtilizator = IdUtilizator },
                                    monument,
                                    Convert.ToDateTime(reader["DataAdaugare"])
                                );

                            monumenteFavorite.Add(favorit);
                        }
                    }
                }
            }
            return monumenteFavorite;
        }
        
        public string AdaugaMonumentFavorit(int IdMonument, int IdUtilizator)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string interogareVerificare = @"SELECT EsteLaFavorite
                                                FROM Favorit 
                                                WHERE IdMonument = @IdMonument AND 
                                                      IdUtilizator = @IdUtilizator";

                using (SqlCommand cmd = new SqlCommand(interogareVerificare, con))
                {
                    cmd.Parameters.AddWithValue("@IdMonument", IdMonument);
                    cmd.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);
                    
                    object existaDeja = cmd.ExecuteScalar();

                    if (existaDeja != null)
                    {
                        int esteLaFavorite = Convert.ToInt32(existaDeja);

                        if (esteLaFavorite == 0)
                        {
                            return "Acest monument deja există în lista dumneavoastră de favorite!";
                        }
                        else
                        {
                            string interogareUpdate = @"UPDATE Favorit
                                                        SET EsteLaFavorite = 0, 
                                                        DataAdaugare = @Data, 
                                                        OraAdaugare = @Ora 
                                                        WHERE IdMonument = @IdMonument  
                                                              AND IdUtilizator = @IdUtilizator";

                            using (SqlCommand cmdUpdate = new SqlCommand(interogareUpdate, con))
                            {
                                cmdUpdate.Parameters.AddWithValue("@Data", DateTime.Now.Date);
                                cmdUpdate.Parameters.AddWithValue("@Ora", DateTime.Now.TimeOfDay);
                                cmdUpdate.Parameters.AddWithValue("@IdMonument", IdMonument);
                                cmdUpdate.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);
                                cmdUpdate.ExecuteNonQuery();
                            }

                            return "Monumentul a fost adăugat în lista de favorite!";
                        }
                    }
                    else
                    {
                        string interogareInsert = @"INSERT INTO Favorit (IdMonument, IdUtilizator, DataAdaugare, OraAdaugare, EsteLaFavorite)
                                                    VALUES (@IdMonument, @IdUtilizator, @Data, @Ora, 0)";

                        using (SqlCommand cmdInsert = new SqlCommand(interogareInsert, con))
                        {
                            cmdInsert.Parameters.AddWithValue("@IdMonument", IdMonument);
                            cmdInsert.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);
                            cmdInsert.Parameters.AddWithValue("@Data", DateTime.Now.Date);
                            cmdInsert.Parameters.AddWithValue("@Ora", DateTime.Now.TimeOfDay);
                            cmdInsert.ExecuteNonQuery();
                        }

                        return "Monumentul a fost adăugat în lista de favorite!";
                    }
                }
            }
        }

        public void StergeMonumentFavorit(int IdMonument, int IdUtilizator)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"UPDATE Favorit
                                    SET EsteLaFavorite = 1
                                    WHERE IdMonument = @IdMonument 
                                        AND IdUtilizator = @IdUtilizator";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdMonument", IdMonument);
                    cmd.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<IstoricNavigari> GetIstoricMonumente(int IdUtilizator)
        {
            List<IstoricNavigari> monumenteVizitate = new List<IstoricNavigari>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"Select M.IdMonument, M.DenumireMonument, M.DescriereMonument, M.Suprafata, M.TipulMonumentului, 
                                      M.SituatieActuala, M.PotentialTuristic, M.IdStrada, M.NumarStrada, 
                                      S.DenumireStrada, L.DenumireLocalitate, R.DenumireRegiune, T.IdTipMonument, T.DenumireTipMonument, M.DataPostare,
                                      I.DataNavigare, I.IdIstoric, I.OraNavigare
                                      FROM Monument M
                                      JOIN IstoriculNavigarilor I On M.IdMonument = I.IdMonument
                                      JOIN Strada S On M.IdStrada = S.IdStrada
                                      JOIN TipMonument T ON M.TipulMonumentului = T.IdTipMonument
                                      JOIN Localitate L On S.IdLocalitate = L.IdLocalitate
                                      JOIN Regiune R On L.IdRegiune = R.IdRegiune
                                      WHERE I.IdUtilizator = @IdUtilizator
                                              AND I.EsteInIstoric = 0
                                      ORDER BY CAST(I.DataNavigare AS DATETIME) + CAST(I.OraNavigare AS DATETIME) DESC";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Monument monument = new Monument(
                                Convert.ToInt32(reader["IdMonument"]),
                                reader["DenumireMonument"].ToString(),
                                reader["DescriereMonument"].ToString(),
                                Convert.ToSingle(reader["Suprafata"]),
                                new TipMonument { IdTipMonument = Convert.ToInt32(reader["IdTipMonument"]), DenumireTipMonument = reader["DenumireTipMonument"].ToString() },
                                Convert.ToInt32(reader["SituatieActuala"]),
                                Convert.ToInt32(reader["NumarStrada"]),
                                new Strada { DenumireStrada = reader["DenumireStrada"].ToString() },
                                new Localitate { DenumireLocalitate = reader["DenumireLocalitate"].ToString() },
                                new Regiune { DenumireRegiune = reader["DenumireRegiune"].ToString() },
                                new Utilizator { IdUtilizator = IdUtilizator },
                                reader["DataPostare"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["DataPostare"]),
                                new List<Imagine>(),
                                new List<Recenzie>()
                                );

                            monument.Imagini = GetImaginiMonument(monument.IdMonument);
                            monument.Recenzii = GetRecenziiMonument(monument.IdMonument);

                            IstoricNavigari istoric = new IstoricNavigari(
                                   Convert.ToInt32(reader["IdIstoric"]),
                                   Convert.ToDateTime(reader["DataNavigare"]),
                                   monument,
                                   new Utilizator { IdUtilizator = IdUtilizator }
                               ); 

                            monumenteVizitate.Add(istoric);
                        }
                    }
                }
            }
            return monumenteVizitate;
        }

        public void SalveazaInIstoric(int IdMonument, int IdUtilizator)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT COUNT(1) 
                                    FROM IstoriculNavigarilor 
                                    WHERE IdUtilizator = @IdUtilizator 
                                            AND IdMonument = @IdMonument 
                                            AND CAST(DataNavigare AS DATE) = CAST(GETDATE() AS DATE)";

                SqlCommand checkCmd = new SqlCommand(interogare, con);
                checkCmd.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);
                checkCmd.Parameters.AddWithValue("@IdMonument", IdMonument);

                int count = (int)checkCmd.ExecuteScalar();

                if (count == 0)
                {
                    string interogareInsert = @"INSERT INTO IstoriculNavigarilor (IdMonument, IdUtilizator, DataNavigare, EsteInIstoric) 
                                              VALUES (@IdMonument, @IdUtilizator, @DataNavigare, 0)";

                    SqlCommand insertCmd = new SqlCommand(interogareInsert, con);
                    insertCmd.Parameters.AddWithValue("@IdMonument", IdMonument);
                    insertCmd.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);
                    insertCmd.Parameters.AddWithValue("@DataNavigare", DateTime.Now);
                    insertCmd.ExecuteNonQuery();
                }
                else
                {
                    string interogareUpdate = @"UPDATE IstoriculNavigarilor 
                                              SET EsteInIstoric = 0, DataNavigare = @DataNavigare
                                              WHERE IdUtilizator = @IdUtilizator 
                                                    AND IdMonument = @IdMonument
                                                    AND CAST(DataNavigare AS DATE) = CAST(GETDATE() AS DATE)";

                    SqlCommand updateCmd = new SqlCommand(interogareUpdate, con);
                    updateCmd.Parameters.AddWithValue("@IdMonument", IdMonument);
                    updateCmd.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);
                    updateCmd.Parameters.AddWithValue("@DataNavigare", DateTime.Now);
                    updateCmd.ExecuteNonQuery();
                }
            }
        }

        public void StergeDinIstoric(int IdMonument, int IdUtilizator)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"UPDATE IstoriculNavigarilor 
                                      SET EsteInIstoric = 1 
                                      WHERE IdMonument = @IdMonument 
                                          AND IdUtilizator = @IdUtilizator";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdMonument", IdMonument);
                    cmd.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Monument> GetMonumentePostate(int IdUtilizator)
        {
            List<Monument> monumentePostate = new List<Monument>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT M.IdMonument, M.DenumireMonument, M.DescriereMonument, M.Suprafata, M.TipulMonumentului, 
                                            M.SituatieActuala, M.PotentialTuristic, M.IdStrada, M.NumarStrada, 
                                            S.DenumireStrada, L.DenumireLocalitate, R.DenumireRegiune, T.DenumireTipMonument, 
                                            M.DataPostare, M.Latitudine, M.Longitudine
                                      FROM Monument M
                                      JOIN Strada S ON M.IdStrada = S.IdStrada
                                      JOIN Localitate L ON S.IdLocalitate = L.IdLocalitate
                                      JOIN Regiune R ON L.IdRegiune = R.IdRegiune
                                      JOIN TipMonument T ON M.TipulMonumentului = T.IdTipMonument
                                      WHERE M.IdUtilizator = @IdUtilizator
                                             AND M.EstePostata = 0";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Monument monument = new Monument(
                                 Convert.ToInt32(reader["IdMonument"]),
                                reader["DenumireMonument"].ToString(),
                                reader["DescriereMonument"].ToString(),
                                Convert.ToSingle(reader["Suprafata"]),
                                new TipMonument { DenumireTipMonument = reader["DenumireTipMonument"].ToString() },
                                Convert.ToInt32(reader["SituatieActuala"]),
                                Convert.ToInt32(reader["NumarStrada"]),
                                new Strada { DenumireStrada = reader["DenumireStrada"].ToString() },
                                new Localitate { DenumireLocalitate = reader["DenumireLocalitate"].ToString() },
                                new Regiune { DenumireRegiune = reader["DenumireRegiune"].ToString() },
                                new Utilizator { IdUtilizator = IdUtilizator },
                                reader["DataPostare"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["DataPostare"]),
                                Convert.ToSingle(reader["Latitudine"]),
                                Convert.ToSingle(reader["Longitudine"]),
                                new List<Imagine>(),
                                new List<Recenzie>()
                                );

                            monument.Imagini = GetImaginiMonument(monument.IdMonument);
                            monument.Recenzii = GetRecenziiMonument(monument.IdMonument);
                            monument.Taguri = GetTaguriMonument(monument.IdMonument);

                            monumentePostate.Add(monument);
                        }
                    }
                }
                return monumentePostate;
            }
        }

        public void StergePostareMonument(int IdMonument, int IdUtilizator)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogareMonument = @"UPDATE Monument 
                                              SET EstePostata = 1
                                              WHERE IdMonument = @IdMonument 
                                                 AND IdUtilizator = @IdUtilizator";

                using (SqlCommand cmd = new SqlCommand(interogareMonument, con))
                {
                    cmd.Parameters.AddWithValue("@IdMonument", IdMonument);
                    cmd.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);
                    cmd.ExecuteNonQuery();
                }

                string interogareRecenzii = @"UPDATE Recenzie 
                                              SET EsteStearsa = 1
                                              WHERE IdMonument = @IdMonument";

                using (SqlCommand cmd = new SqlCommand(interogareRecenzii, con))
                {
                    cmd.Parameters.AddWithValue("@IdMonument", IdMonument);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int GetORCreateREGIUNE(string denumireRegiune)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT IdRegiune 
                                      FROM Regiune 
                                      WHERE DenumireRegiune = @denumireRegiune";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@denumireRegiune", denumireRegiune);

                    object idRezultat = cmd.ExecuteScalar();
                    if (idRezultat != null)
                        return Convert.ToInt32(idRezultat);
                }

                string interogareInsert = @"INSERT INTO Regiune (DenumireRegiune)
                                            OUTPUT INSERTED.IdRegiune
                                            VALUES (@denumireRegiune)";

                using (SqlCommand cmd = new SqlCommand(interogareInsert, con))
                {
                    cmd.Parameters.AddWithValue("@denumireRegiune", denumireRegiune);
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public int GetORCreateLOCALITATE(string denumireLocalitate, int idRegiune)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT IdLocalitate   
                                      FROM Localitate 
                                      WHERE DenumireLocalitate = @denumireLocalitate 
                                            AND IdRegiune = @idRegiune";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@denumireLocalitate", denumireLocalitate);
                    cmd.Parameters.AddWithValue("@idRegiune", idRegiune);

                    object idRezultat = cmd.ExecuteScalar();
                    if (idRezultat != null)
                        return Convert.ToInt32(idRezultat);
                }

                string interogareInsert = @"INSERT INTO Localitate (DenumireLocalitate, IdRegiune)
                                            OUTPUT INSERTED.IdLocalitate
                                            VALUES (@denumireLocalitate, @idRegiune)";

                using (SqlCommand cmd = new SqlCommand(interogareInsert, con))
                {
                    cmd.Parameters.AddWithValue("@denumireLocalitate", denumireLocalitate);
                    cmd.Parameters.AddWithValue("@idRegiune", idRegiune);
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public int GetORCreateSTRADA(string denumireStrada, int idLocalitate)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT IdStrada 
                                      FROM Strada 
                                      WHERE DenumireStrada = @denumire 
                                            AND IdLocalitate = @idLocalitate";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@denumire", denumireStrada);
                    cmd.Parameters.AddWithValue("@idLocalitate", idLocalitate);

                    object idRezultat = cmd.ExecuteScalar();
                    if (idRezultat != null)
                        return Convert.ToInt32(idRezultat);
                }

                string interogareInsert = @"INSERT INTO Strada (DenumireStrada, IdLocalitate)
                                            OUTPUT INSERTED.IdStrada
                                            VALUES (@denumire, @idLocalitate)";

                using (SqlCommand cmd = new SqlCommand(interogareInsert, con))
                {
                    cmd.Parameters.AddWithValue("@denumire", denumireStrada);
                    cmd.Parameters.AddWithValue("@idLocalitate", idLocalitate);
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public int GetORCreateTIPMONUMENT(string denumireTipMonument)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT IdTipMonument 
                                      FROM TipMonument
                                      WHERE DenumireTipMonument = @denumireTipMonument";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@denumireTipMonument", denumireTipMonument);

                    object idRezultat = cmd.ExecuteScalar();
                    if (idRezultat != null)
                        return Convert.ToInt32(idRezultat);
                }

                string interogareInsert = @"INSERT INTO TipMonument (DenumireTipMonument)
                                            VALUES (@denumireTipMonument);
                                            SELECT CAST(SCOPE_IDENTITY() AS int);";

                using (SqlCommand cmd = new SqlCommand(interogareInsert, con))
                {
                    cmd.Parameters.AddWithValue("@denumireTipMonument", denumireTipMonument);
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public int PosteazaMonument(Monument monument)
        {
            int idMonumentNou = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                int idRegiune = GetORCreateREGIUNE(monument.Regiune.DenumireRegiune);
                int idLocalitate = GetORCreateLOCALITATE(monument.Localitate.DenumireLocalitate, idRegiune);
                int idStrada = GetORCreateSTRADA(monument.Strada.DenumireStrada, idLocalitate);
                int idTipMonument = GetORCreateTIPMONUMENT(monument.TipMonument.DenumireTipMonument);

                const string interogare = @"SELECT IdMonument 
                                            FROM Monument 
                                            WHERE DenumireMonument = @denumireMonument 
                                                AND IdStrada = @idStrada
                                                AND NumarStrada = @numarStrada";

                using (var cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@denumireMonument", monument.DenumireMonument);
                    cmd.Parameters.AddWithValue("@idStrada", idStrada);
                    cmd.Parameters.AddWithValue("@numarStrada", monument.NumarStrada);

                    if (cmd.ExecuteScalar() != null)
                    {
                        MessageBox.Show("Monumentul există deja în baza de date!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return 0;
                    }
                }

                const string sqlInsert = @"INSERT INTO Monument (DenumireMonument,DescriereMonument, Suprafata, TipulMonumentului, SituatieActuala, 
                                                    PotentialTuristic, IdStrada, NumarStrada, IdUtilizator, EstePostata, DataPostare, Latitudine, Longitudine)
                                          VALUES (@denumireMonument, @descriereMonument, @suprafata, @tipulMonumentului, @situatieActuala, @potentialTuristic,
                                                   @idStrada, @numarStrada, @idUtilizator, @estePostata, @dataPostare, @latitudine, @longitudine);
                                         SELECT CAST(SCOPE_IDENTITY() AS int);";

                using (var insertCmd = new SqlCommand(sqlInsert, con))
                {
                    insertCmd.Parameters.AddWithValue("@denumireMonument", monument.DenumireMonument);
                    insertCmd.Parameters.AddWithValue("@descriereMonument", monument.DescriereMonument);
                    insertCmd.Parameters.AddWithValue("@suprafata", monument.Suprafata);
                    insertCmd.Parameters.AddWithValue("@tipulMonumentului", idTipMonument);
                    insertCmd.Parameters.AddWithValue("@situatieActuala", monument.SituatieActuala);
                    insertCmd.Parameters.AddWithValue("@potentialTuristic", monument.PotentialTuristic);
                    insertCmd.Parameters.AddWithValue("@idStrada", idStrada);
                    insertCmd.Parameters.AddWithValue("@numarStrada", monument.NumarStrada);
                    insertCmd.Parameters.AddWithValue("@idUtilizator", monument.Utilizator.IdUtilizator);
                    insertCmd.Parameters.AddWithValue("@estePostata", 0);
                    insertCmd.Parameters.AddWithValue("@dataPostare", monument.DataPostare ?? DateTime.Now);
                    insertCmd.Parameters.AddWithValue("@latitudine", monument.Latitudine);
                    insertCmd.Parameters.AddWithValue("@longitudine", monument.Longitudine);

                    idMonumentNou = (int)insertCmd.ExecuteScalar();

                    if (monument.Imagini != null && monument.Imagini.Count > 0)
                    {
                        foreach (var imagine in monument.Imagini)
                        {
                            const string sqlInsertImagine = @"INSERT INTO Imagine (IdMonument, Denumirefisier)
                                                       VALUES (@idMonument, @denumireFisier)";

                            using (var insertImgCmd = new SqlCommand(sqlInsertImagine, con))
                            {
                                insertImgCmd.Parameters.AddWithValue("@idMonument", idMonumentNou);
                                insertImgCmd.Parameters.AddWithValue("@denumireFisier", imagine.DenumireFisier);
                                insertImgCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            return idMonumentNou;
        }

        public void ActualizeazaMonument(Monument monument, List<Imagine> imaginiInitiale)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string interogareUpdateRegiune = @"UPDATE Regiune 
                                                   SET DenumireRegiune = @DenumireRegiune 
                                                   WHERE IdRegiune = @IdRegiune";

                using (SqlCommand cmd = new SqlCommand(interogareUpdateRegiune, con))
                {
                    cmd.Parameters.AddWithValue("@DenumireRegiune", monument.Regiune.DenumireRegiune);
                    cmd.Parameters.AddWithValue("@IdRegiune", monument.Regiune.IdRegiune);
                    cmd.ExecuteNonQuery();
                }

                string interogareUpdateLocalitate = @"UPDATE Localitate 
                                                      SET DenumireLocalitate = @DenumireLocalitate 
                                                      WHERE IdLocalitate = @IdLocalitate";

                using (SqlCommand cmd = new SqlCommand(interogareUpdateLocalitate, con))
                {
                    cmd.Parameters.AddWithValue("@DenumireLocalitate", monument.Localitate.DenumireLocalitate);
                    cmd.Parameters.AddWithValue("@IdLocalitate", monument.Localitate.IdLocalitate);
                    cmd.ExecuteNonQuery();
                }

                string interogareUpdateStrada = @"UPDATE Strada 
                                                  SET DenumireStrada = @DenumireStrada 
                                                  WHERE IdStrada = @IdStrada";

                using (SqlCommand cmd = new SqlCommand(interogareUpdateStrada, con))
                {
                    cmd.Parameters.AddWithValue("@DenumireStrada", monument.Strada.DenumireStrada);
                    cmd.Parameters.AddWithValue("@IdStrada", monument.Strada.IdStrada);
                    cmd.ExecuteNonQuery();
                }

                string interogareUpdateMonument = @"UPDATE Monument 
                                                    SET 
                                                    DenumireMonument = @DenumireMonument,
                                                    DescriereMonument = @DescriereMonument,
                                                    Suprafata = @Suprafata,
                                                    TipulMonumentului = @TipulMonumentului,
                                                    SituatieActuala = @SituatieActuala,
                                                    PotentialTuristic = @PotentialTuristic,
                                                    IdStrada = @IdStrada,
                                                    NumarStrada = @NumarStrada,
                                                    Latitudine = @Latitudine,
                                                    Longitudine = @Longitudine
                                                    WHERE IdMonument = @IdMonument";

                using (SqlCommand cmd = new SqlCommand(interogareUpdateMonument, con))
                {
                    cmd.Parameters.AddWithValue("@DenumireMonument", monument.DenumireMonument);
                    cmd.Parameters.AddWithValue("@DescriereMonument", monument.DescriereMonument);
                    cmd.Parameters.AddWithValue("@Suprafata", monument.Suprafata);
                    cmd.Parameters.AddWithValue("@TipulMonumentului", monument.TipMonument.IdTipMonument);
                    cmd.Parameters.AddWithValue("@SituatieActuala", monument.SituatieActuala);
                    cmd.Parameters.AddWithValue("@PotentialTuristic", monument.PotentialTuristic);
                    cmd.Parameters.AddWithValue("@IdStrada", monument.Strada.IdStrada);
                    cmd.Parameters.AddWithValue("@NumarStrada", monument.NumarStrada);
                    cmd.Parameters.AddWithValue("@Latitudine", monument.Latitudine);
                    cmd.Parameters.AddWithValue("@Longitudine", monument.Longitudine);
                    cmd.Parameters.AddWithValue("@IdMonument", monument.IdMonument);
                    cmd.ExecuteNonQuery();
                }

                if (monument.Taguri != null)
                {
                    string taguriSterse = @"DELETE FROM TagAsociat 
                                            WHERE IdMonument = @IdMonument";

                    using (SqlCommand cmd = new SqlCommand(taguriSterse, con))
                    {
                        cmd.Parameters.AddWithValue("@IdMonument", monument.IdMonument);
                        cmd.ExecuteNonQuery();
                    }

                    foreach (Tag tag in monument.Taguri)
                    {
                        string interogareInsertTag = @"INSERT INTO TagAsociat (IdMonument, IdTag) 
                                                       VALUES (@IdMonument, @IdTag)";

                        using (SqlCommand cmd = new SqlCommand(interogareInsertTag, con))
                        {
                            cmd.Parameters.AddWithValue("@IdMonument", monument.IdMonument);
                            cmd.Parameters.AddWithValue("@IdTag", tag.IdTag);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                var imaginiNoi = monument.Imagini
                    .Where(img => !imaginiInitiale.Any(init => init.DenumireFisier == img.DenumireFisier))
                    .ToList();

                var imaginiSterse = imaginiInitiale
                    .Where(init => !monument.Imagini.Any(img => img.DenumireFisier == init.DenumireFisier))
                    .ToList();

                foreach (var img in imaginiSterse)
                {
                    string caleFisier = Path.Combine(Application.StartupPath, img.DenumireFisier);
                    if (File.Exists(caleFisier))
                        File.Delete(caleFisier);

                    string stergeImagine = @"DELETE FROM Imagine 
                                        WHERE IdImagine = @IdImagine";

                    using (SqlCommand cmd = new SqlCommand(stergeImagine, con))
                    {
                        cmd.Parameters.AddWithValue("@IdImagine", img.IdImagine);
                        cmd.ExecuteNonQuery();
                    }
                }

                foreach (var img in imaginiNoi)
                {
                    string inserareImagine = @"INSERT INTO Imagine (IdMonument, DenumireFisier) 
                                               VALUES (@IdMonument, @DenumireFisier)";

                    using (SqlCommand cmd = new SqlCommand(inserareImagine, con))
                    {
                        cmd.Parameters.AddWithValue("@IdMonument", monument.IdMonument);
                        cmd.Parameters.AddWithValue("@DenumireFisier", img.DenumireFisier);
                        cmd.ExecuteNonQuery();
                    }
                }

            }
        }

        public Conversatie GetConversatie(int idConversatie)
        {
            Conversatie conversatie = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open(); 
                string interogare = @"SELECT C.IdConversatie, C.IdExpeditor, C.IdDestinatar, C.IdMonument,
                                            U1.NumeUtilizator AS NumeExpeditor, 
                                            U2.NumeUtilizator AS NumeDestinatar,
                                            M.DenumireMonument AS DenumireMonument,
                                            M.IdMonument AS IdMonument
                                      FROM Conversatie C
                                      JOIN Utilizator U1 ON C.IdExpeditor = U1.IdUtilizator
                                      JOIN Utilizator U2 ON C.IdDestinatar = U2.IdUtilizator
                                      JOIN Monument M ON C.IdMonument = M.IdMonument
                                      WHERE C.IdConversatie = @IdConversatie";

                SqlCommand cmd = new SqlCommand(interogare, con);
                cmd.Parameters.AddWithValue("@IdConversatie", idConversatie);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int idExpeditor = Convert.ToInt32(reader["IdExpeditor"]);
                    int idDestinatar = Convert.ToInt32(reader["IdDestinatar"]);

                    Utilizator expeditor = GetUtilizator(idExpeditor);
                    Utilizator destinatar = GetUtilizator(idDestinatar);

                    Monument monument = new Monument
                    {
                        IdMonument = Convert.ToInt32(reader["IdMonument"]),
                        DenumireMonument = reader["DenumireMonument"].ToString()
                    };

                    conversatie = new Conversatie
                    (
                        Convert.ToInt32(reader["IdConversatie"]),
                        expeditor,
                        destinatar,
                        monument
                    );
                }
            }
            return conversatie;
        }

        public List<Conversatie> GetConversatii(int IdUtilizator)
        {
            List<Conversatie> conversatii = new List<Conversatie>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT C.IdConversatie, C.IdExpeditor, C.IdDestinatar, C.IdMonument,
                                        U1.NumeUtilizator AS NumeExpeditor, 
                                        U2.NumeUtilizator AS NumeDestinatar,
                                        M.DenumireMonument AS DenumireMonument, EsteStearsa
                                      FROM Conversatie C
                                      JOIN Utilizator U1 ON C.IdExpeditor = U1.IdUtilizator
                                      JOIN Utilizator U2 ON C.IdDestinatar = U2.IdUtilizator
                                      JOIN Monument M ON C.IdMonument = M.IdMonument
                                      WHERE (C.IdExpeditor = @IdUtilizator OR C.IdDestinatar = @IdUtilizator) 
                                                   AND C.EsteStearsa = 0";

                SqlCommand cmd = new SqlCommand(interogare, con);
                cmd.Parameters.AddWithValue("@IdUtilizator", IdUtilizator);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int idExpeditor = Convert.ToInt32(reader["IdExpeditor"]);
                    int idDestinatar = Convert.ToInt32(reader["IdDestinatar"]);

                    Utilizator expeditor = GetUtilizator(idExpeditor);
                    Utilizator destinatar = GetUtilizator(idDestinatar);

                    Monument monument = new Monument
                    {
                        IdMonument = Convert.ToInt32(reader["IdMonument"]),
                        DenumireMonument = reader["DenumireMonument"].ToString()
                    };

                    Conversatie conversatie = new Conversatie
                    (
                        Convert.ToInt32(reader["IdConversatie"]),
                        expeditor,
                        destinatar,
                        monument
                    );

                    conversatii.Add(conversatie);
                }
            }
            return conversatii;
        }

        public List<Mesaj> GetMesaje(int IdConversatie)
        {
            List<Mesaj> mesaje = new List<Mesaj>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT *
                                     FROM Mesaj
                                     WHERE IdConversatie = @IdConversatie AND EsteSters = 0
                                     ORDER BY DataTrimitere ASC";

                SqlCommand cmd = new SqlCommand(interogare, con);
                cmd.Parameters.AddWithValue("@IdConversatie", IdConversatie);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int idExpeditor = Convert.ToInt32(reader["IdExpeditor"]);
                    Utilizator expeditor = GetUtilizator(idExpeditor);  

                    Mesaj mesaj = new Mesaj
                    (
                        Convert.ToInt32(reader["IdMesaj"]),
                        GetConversatie(Convert.ToInt32(reader["IdConversatie"])),
                        expeditor, 
                        reader["ContinutMesaj"].ToString(),
                        Convert.ToDateTime(reader["DataTrimitere"])
                    );

                    mesaje.Add(mesaj);
                }
            }
            return mesaje;
        }

        public void AdaugaMesaj(int idConversatie, int idExpeditor, string continut)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string interogare = @"INSERT INTO Mesaj (IdConversatie, IdExpeditor, ContinutMesaj, DataTrimitere, EsteSters)
                                      VALUES (@IdConversatie, @IdExpeditor, @Continut, GETDATE(), 0)";

                SqlCommand cmd = new SqlCommand(interogare, con);
                cmd.Parameters.AddWithValue("@IdConversatie", idConversatie);
                cmd.Parameters.AddWithValue("@IdExpeditor", idExpeditor);
                cmd.Parameters.AddWithValue("@Continut", continut);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Utilizator GetProprietarMonument(int idMonument)
        {
            Utilizator proprietar = null;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string interogare = @"SELECT U.IdUtilizator, U.NumeUtilizator, U.EmailUtilizator, U.ParolaUtilizator, U.NumarTelefon, 
                                            TU.IdTipUtilizator, TU.DenumireTipUtilizator
                                      FROM Utilizator U
                                      JOIN Monument M ON U.IdUtilizator = M.IdUtilizator
                                      JOIN TipUtilizator TU ON U.TipUtilizator = TU.IdTipUtilizator 
                                      WHERE M.IdMonument = @idMonument";

                using (SqlCommand cmd = new SqlCommand(interogare, conn))
                {
                    cmd.Parameters.AddWithValue("@idMonument", idMonument);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            try
                            {
                                proprietar = new Utilizator
                                {
                                    IdUtilizator = Convert.ToInt32(reader["IdUtilizator"]),
                                    NumeUtilizator = reader["NumeUtilizator"].ToString() ,
                                    EmailUtilizator = reader["EmailUtilizator"].ToString(),
                                    ParolaUtilizator = reader["ParolaUtilizator"].ToString(),
                                    NumarTelefon = reader["NumarTelefon"].ToString(),
                                    TipUtilizator = new TipUtilizator(
                                        Convert.ToInt32(reader["IdTipUtilizator"]),
                                        reader["DenumireTipUtilizator"].ToString()
                                    )
                                };
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Eroare la conversia datelor din baza de date: " + ex.Message);
                            }
                        }
                    }
                }
            }
            return proprietar;
        }

        public Conversatie GetConversatieIntreUtilizatori(int idUtilizator1, int idUtilizator2, int idMonument)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"SELECT C.IdConversatie, C.IdExpeditor, C.IdDestinatar, C.IdMonument, C.EsteStearsa,
                                        U1.NumeUtilizator AS NumeExpeditor,
                                        U2.NumeUtilizator AS NumeDestinatar,
                                        M.DenumireMonument AS DenumireMonument
                                    FROM Conversatie C
                                    JOIN Utilizator U1 ON C.IdExpeditor = U1.IdUtilizator
                                    JOIN Utilizator U2 ON C.IdDestinatar = U2.IdUtilizator
                                    JOIN Monument M ON C.IdMonument = M.IdMonument
                                    WHERE C.IdMonument = @IdMonument AND ((C.IdExpeditor = @IdUtilizator1 AND C.IdDestinatar = @IdUtilizator2)
                                        OR (C.IdExpeditor = @IdUtilizator2 AND C.IdDestinatar = @IdUtilizator1)) AND C.EsteStearsa = 0";

                SqlCommand cmd = new SqlCommand(interogare, con);
                cmd.Parameters.AddWithValue("@IdUtilizator1", idUtilizator1);
                cmd.Parameters.AddWithValue("@IdUtilizator2", idUtilizator2);
                cmd.Parameters.AddWithValue("@IdMonument", idMonument);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    var expeditor = new Utilizator
                    {
                        IdUtilizator = Convert.ToInt32(reader["IdExpeditor"]),
                        NumeUtilizator = reader["NumeExpeditor"].ToString()
                    };

                    var destinatar = new Utilizator
                    {
                        IdUtilizator = Convert.ToInt32(reader["IdDestinatar"]),
                        NumeUtilizator = reader["NumeDestinatar"].ToString()
                    };

                    var monument = new Monument
                    {
                        IdMonument = Convert.ToInt32(reader["IdMonument"]),
                        DenumireMonument = reader["DenumireMonument"].ToString()
                    };

                    return new Conversatie
                    {
                        IdConversatie = Convert.ToInt32(reader["IdConversatie"]),
                        Expeditor = expeditor,
                        Destinatar = destinatar,
                        Monument = monument
                    };
                }
            }
            return null;
        }

        public int CreeazaConversatie(Conversatie conversatie)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"INSERT INTO Conversatie (IdExpeditor, IdDestinatar, IdMonument, EsteStearsa)
                                      VALUES (@IdExpeditor, @IdDestinatar, @IdMonument, 0);
                                      SELECT CAST(SCOPE_IDENTITY() AS INT);";

                SqlCommand cmd = new SqlCommand(interogare, con);
                cmd.Parameters.AddWithValue("@IdExpeditor", conversatie.Expeditor.IdUtilizator);
                cmd.Parameters.AddWithValue("@IdDestinatar", conversatie.Destinatar.IdUtilizator);
                cmd.Parameters.AddWithValue("@IdMonument", conversatie.Monument.IdMonument);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void StergeMesaj(int IdMesaj)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"UPDATE Mesaj
                                      SET EsteSters = 1
                                      WHERE IdMesaj = @IdMesaj";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdMesaj", IdMesaj);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void StergeConversatie(int idConversatie)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string interogare = @"UPDATE Conversatie 
                                    SET EsteStearsa = 1
                                    WHERE IdConversatie = @IdConversatie";

                using (SqlCommand cmd = new SqlCommand(interogare, con))
                {
                    cmd.Parameters.AddWithValue("@IdConversatie", idConversatie);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
