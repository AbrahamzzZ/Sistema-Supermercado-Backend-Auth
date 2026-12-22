namespace Domain.Model
{
    public class Rol
    {
        public int IdRol { get; set; }

        public string? Nombre { get; set; }

        public DateTime? Fecha_Creacion { get; set; }

        public virtual ICollection<Permiso> Permisos { get; set; } = new List<Permiso>();

        public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}
