using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoBibliotecaVirtual.Models
{
    [Table("LOGROS")] // !!!NUEVO¡¡¡ // Definimos la tabla de logros dentro de la base de datos                   
    public class Logros // !!!NUEVO¡¡¡ // Esta clase representa un logro dentro de la biblioteca
    {
        private int id;
        private string nombre;
        private string descripcion;
        private string medallaAsociada;
        private TipoLogro tipo;
        private int meta;

        // !!!NUEVO¡¡¡ // Constructor actualizado para inicializar el registro de datos de un nuevo logro
        public Logros(string nombre, string descripcion, string medallaAsociada, TipoLogro tipo, int meta)
        {
            this.Nombre = nombre;
            this.Descripcion = descripcion;
            this.MedallaAsociada = medallaAsociada;
            this.Tipo = tipo;
            this.Meta = meta;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ID_LOGRO")]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("NOMBRE_LOGRO")]
        public string Nombre { get; set; }

        [Required]
        [MaxLength(300)]
        [Column("DESCRIPCION")]
        public string Descripcion { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("MEDALLA_ASOCIADA")]
        public string MedallaAsociada { get; set; }

        [Required]
        [Column("TIPO_LOGRO")]
        public TipoLogro Tipo { get; set; }

        [Required]
        [Column("META")]
        public int Meta { get; set; }

        // Métodos de impresión para consulta

    }

    // Enum para los tipos de logros
    public enum TipoLogro
    {
        PrimerLibroAgregado,
        CincoLibrosAgregados,
        // Otros tipos según necesidades
    }
}
