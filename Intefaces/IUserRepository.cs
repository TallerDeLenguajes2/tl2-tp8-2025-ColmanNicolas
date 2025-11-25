namespace tl2_tp8_2025_ColmanNicolas.Interfaces
{
    public interface IUserRepository
    {
        Usuario GetUser(string username, string password);

    }
}