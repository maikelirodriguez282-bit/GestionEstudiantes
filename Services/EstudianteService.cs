using System.Collections.Generic;
using System.Linq;
using GestionEstudiantes.Models;
using GestionEstudiantes.Data;

namespace GestionEstudiantes.Services
{
    public class EstudianteService
    {
        private EstudianteRepository repo = new EstudianteRepository();

        public List<Estudiante> ObtenerOrdenados()
        {
            return repo.ObtenerTodos()
                       .OrderByDescending(e => e.Promedio)
                       .ToList();
        }

        public List<Estudiante> BuscarPorCarrera(string carrera)
        {
            return repo.ObtenerTodos()
                       .Where(e => e.Carrera.ToLower() == carrera.ToLower())
                       .OrderByDescending(e => e.Promedio)
                       .ToList();
        }

        public void Registrar(Estudiante estudiante)
        {
            repo.Insertar(estudiante);
        }

        public void Actualizar(Estudiante estudiante)
        {
            repo.Actualizar(estudiante);
        }

        public void Eliminar(int id)
        {
            repo.Eliminar(id);
        }
    }
}