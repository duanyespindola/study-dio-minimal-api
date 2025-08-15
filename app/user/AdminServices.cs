using MinimalApi.Infra.Database;

namespace MinimalApi.User;

public interface IAdminServices
{
    Admin? Login(LoginDTO loginDTO);
}
public class AdminServices : IAdminServices
{
    private readonly DatabaseContext _db;

    public AdminServices(DatabaseContext db)
    {
        _db = db;
    }

    public Admin? Login(LoginDTO loginDTO)
    {
        return _db.Admins
                       .Where(admin => admin.Email == loginDTO.Email && admin.Password == loginDTO.Password)
                       .FirstOrDefault();
    }
}