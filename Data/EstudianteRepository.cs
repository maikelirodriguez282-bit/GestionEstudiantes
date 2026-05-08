using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Configuration;
using GestionEstudiantes.Models;

namespace GestionEstudiantes.Data
{
    public class EstudianteRepository
    {
        private readonly string conexion = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

        public List<Estudiante> ObtenerTodos()
        {
            List<Estudiante> lista = new List<Estudiante>();

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                string query = "SELECT * FROM Estudiantes";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Estudiante
                        {
                            Id = (int)dr["Id"],
                            Nombre = dr["Nombre"].ToString(),
                            Carrera = dr["Carrera"].ToString(),
                            Promedio = (decimal)dr["Promedio"]
                        });
                    }
                }
            }

            return lista;
        }

        public void Actualizar(Estudiante estudiante)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();

                string query = "UPDATE Estudiantes SET Nombre=@n, Carrera=@c, Promedio=@p WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@n", estudiante.Nombre);
                    cmd.Parameters.AddWithValue("@c", estudiante.Carrera);
                    cmd.Parameters.AddWithValue("@p", estudiante.Promedio);
                    cmd.Parameters.AddWithValue("@id", estudiante.Id);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();

                string query = "DELETE FROM Estudiantes WHERE Id=@id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Insertar(Estudiante estudiante)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();

                string query = "INSERT INTO Estudiantes (Nombre, Carrera, Promedio) VALUES (@n, @c, @p)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@n", estudiante.Nombre);
                    cmd.Parameters.AddWithValue("@c", estudiante.Carrera);
                    cmd.Parameters.AddWithValue("@p", estudiante.Promedio);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}