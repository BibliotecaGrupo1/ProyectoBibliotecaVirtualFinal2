using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoBibliotecaVirtual.Models
{
    [Table("SESION_USUARIOS")]
    public class SesionUsuario: Usuario // !!!NUEVO¡¡¡ // Se dividió la manera en que registramos los datos, tanto personales como de perfil y se está utilizando el formato de herencia de datos para la correcta clasificación de datos de un usuario
    {
        private DateTime fechaRegistro;
        private string nombreUsuario;
        private string correo;
        private string contraseña;
        private List<Libro> libroUsuarios;
        private List<Logros> logroUsuarios;

        public SesionUsuario(string nombres, string apellidos, DateTime fechaNacimiento, string nombreUsuario, string correo, string contraseña) : base(nombres, apellidos, fechaNacimiento)
        {
            this.NombreUsuario = nombreUsuario;
            this.Correo = correo;
            this.Contraseña = contraseña;
            this.libroUsuarios = new List<Libro>();
            this.logroUsuarios = new List<Logros>();
        }

        [Required]
        [Column("FECHA_REGISTRO")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(100)]
        [Column("NOMBRE_USUARIO")]
        public string NombreUsuario { get; set; }

        [Required]
        [Column("E-MAIL")]
        public string Correo { get; set; }

        [Required]
        [Column("CLAVE_USUARIO")]
        public string Contraseña { get; set; }

        [Required]
        [Column("LIRBOS_USUARIO")]
        public List<Libro> LibroUsuarios { get; set; }
        [NotMapped]
        public object LibrosUsuarios { get; internal set; }
        [Required]
        [Column("LOGROS_USUARIO")]
        public List<Logros> LogroUsuarios { get; set; }
        [NotMapped]
        public object LogrosUsuarios { get; internal set; }
        public IEnumerable<Logros> Logros { get; internal set; }

        public void ImprimirSesionUsuario()
        {
            ImprimirUsuario();
            Console.WriteLine("..............................................");
            Console.WriteLine(" DATOS DEL PERFIL DEL USUARIO: ");
            Console.WriteLine($" Fecha de registro: {FechaRegistro}");
            Console.WriteLine($" Nombre de Usuario: {NombreUsuario}");
            Console.WriteLine($" E-Mail: {Correo}");
        }

        public void ImprimirSesionUsuarioParaAdministrador()
        {
            ImprimirUsuarioParaAdministrador();
            Console.WriteLine("..............................................");
            Console.WriteLine(" DATOS DEL PERFIL DEL USUARIO: ");
            Console.WriteLine($" Fecha de registro: {FechaRegistro}");
            Console.WriteLine($" Nombre de Usuario: {NombreUsuario}");
            Console.WriteLine($" E-Mail: {Correo}");
            Console.WriteLine($" Contraseña: {Contraseña}");
        }

        public void AñadirLibroUsuario(Libro AggLibro) // Esta funcion agrega los items de la lista Libros a una nuevalista dentro de la clase Usuario como libros leidos o en lectura para un determinado Usuario
        {
            if (this.libroUsuarios == null)
            {
                this.libroUsuarios = new List<Libro>();
            }
            this.libroUsuarios.Add(AggLibro);
        }

        public void ImprimirListaLibros()
        {
            this.libroUsuarios.ForEach(librerias => librerias.ImprimirLibro());
        }
        public void AñadirLogroUsuario(Logros AggLogro) // Esta funcion agrega los items de la lista Logros a una nuevalista dentro de la clase Usuario como logros obtenidos por un determinado Usuario
        {
            if (this.logroUsuarios == null)
            {
                this.logroUsuarios = new List<Logros>();
            }
            this.logroUsuarios.Add(AggLogro);
        }
    }
}
