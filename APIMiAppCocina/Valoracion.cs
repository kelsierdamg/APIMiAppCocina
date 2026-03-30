namespace APIMiAppCocina
{
    public class Valoracion
    {
        public int Id { get; set; }

        public int UsuarioValoradoId { get; set; }
        public int UsuarioQueValoraId { get; set; }

        public int Puntuacion { get; set; } 
    }
}
