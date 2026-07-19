using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PQRSUsuario.Developer.Model
{
    [Table("usuarios")]
    public class Usuario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("usuarioid")]
        public int UsuarioId { get; set; }

        [Column("rolid")]
        public int RolId { get; set; }

        [Column("dependenciaid")]
        public int DependenciaId { get; set; }

        [Column("ciudad")]
        public int CiudadId { get; set; }

        [Column("tipodocumento")]
        public string TipoDocumento { get; set; } = string.Empty;

        [Column("numerodocumento")]
        public string NumeroDocumento { get; set; } = string.Empty;

        [Column("nombrecompleto")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Column("correoelectronico")]
        public string CorreoElectronico { get; set; } = string.Empty;

        [Column("telefono")]
        public string Telefono { get; set; } = string.Empty;

        [Column("direccion")]
        public string Direccion { get; set; } = string.Empty;

        // Constructor parametrizado
        public Usuario(int rolId, int dependenciaId, int ciudad, string tipoDocumento, string numeroDocumento,
                       string nombreCompleto, string correoElectronico, string telefono, string direccion)
        {
            RolId = rolId;
            DependenciaId = dependenciaId;
            CiudadId = ciudad;
            TipoDocumento = tipoDocumento;
            NumeroDocumento = numeroDocumento;
            NombreCompleto = nombreCompleto;
            CorreoElectronico = correoElectronico;
            Telefono = telefono;
            Direccion = direccion;
        }

        public Usuario()
        {
        }
    }
}
