using ActividadS3.Models;
using Microsoft.AspNetCore.Mvc;
using ActividadS3.Models;

namespace WebApi2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibroController : ControllerBase
    {
        private static List<Libro> ListaGlobal = new List<Libro>()
        {
            new Libro { Id = 1, Titulo = "La balada del nunca jamás", Autor = "Stephanie Garber", Paginas = 286, EstaDisponible = true },
            new Libro { Id = 2, Titulo = "Una corte de alas y ruina", Autor = "Sarah J. Maas", Paginas = 456, EstaDisponible = true }
        };

        [HttpGet]
        public List<Libro> Get()
        {
            List<Libro> ListaLibros = new List<Libro>();

            Libro libro = new Libro();
            libro.Id = 1;
            libro.Titulo = "La balada del nunca jamás";
            libro.Autor = "Stephanie Garber";
            libro.Paginas = 286;
            libro.EstaDisponible = true;
            ListaLibros.Add(libro);

            libro = new Libro();
            libro.Id = 2;
            libro.Titulo = "Una corte de alas y ruina";
            libro.Autor = "Sarah J. Maas";
            libro.Paginas = 456;
            libro.EstaDisponible = true;
            ListaLibros.Add(libro);

            return ListaLibros;
        }

        [HttpGet("{id}")]
        public string Get(int id)
        {
            var libro = ListaGlobal.FirstOrDefault(l => l.Id == id);
            if (libro == null)
            {
                return "No se encontró el libro";
            }
            return libro.Titulo;
        }

        [HttpPost]
        public string Post(Libro libro)
        {
            ListaGlobal.Add(libro);
            return "Libro creado correctamente";
        }

        [HttpPut("{id}")]
        public string Put(int id, Libro libroModificado)
        {
            var libro = ListaGlobal.FirstOrDefault(l => l.Id == id);
            if (libro != null)
            {
                libro.Titulo = libroModificado.Titulo;
                libro.Autor = libroModificado.Autor;
                libro.Paginas = libroModificado.Paginas;
                libro.EstaDisponible = libroModificado.EstaDisponible;
                return "Libro actualizado correctamente";
            }
            return "No se encontró el libro";
        }

        [HttpDelete("{id}")]
        public string Delete(int id)
        {
            var libro = ListaGlobal.FirstOrDefault(l => l.Id == id);
            if (libro != null)
            {
                ListaGlobal.Remove(libro);
                return "Libro eliminado correctamente";
            }
            return "No se encontró el libro";
        }
    }
}
