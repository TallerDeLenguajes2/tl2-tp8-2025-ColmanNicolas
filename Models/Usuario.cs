namespace tl2_tp8_2025_ColmanNicolas.Models
{
    public class Usuario
    {
        public int IdUser { get; set; }
        public string Nombre { get; set; }
        public string User { get; set; }
        public string Pass { get; set; }
        public string Rol { get; set; }

        public Usuario() { }

        public Usuario(int id_, string nom_, string user_, string pass_, string rol_)
        {
            this.IdUser = id_;
            this.Nombre = nom_;
            this.User = user_;
            this.Pass = pass_;
            this.Rol = rol_;
        }
    }
}