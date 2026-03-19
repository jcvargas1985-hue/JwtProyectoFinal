namespace JwtProyectoFinal.Entidades
{
    public class UserToken
    {
        public string Token { get; set; }
        public DateTime Expiration { get; set; }
        public string Email { get; set; }
    }
}
