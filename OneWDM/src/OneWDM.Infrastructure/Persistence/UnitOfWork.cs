using OneWDM.Domain.Interfaces;
using OneWDM.Infrastructure.Persistence;
using OneWDM.Infrastructure.Repositories;

namespace OneWDM.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public IUserRepository Users { get; }
    public IRoleRepository Roles { get; }
    public IPhongBanRepository PhongBans { get; }
    public ICongNhatRepository CongNhats { get; }
    public ICongKyRepository CongKys { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Users = new UserRepository(context);
        Roles = new RoleRepository(context);
        PhongBans = new PhongBanRepository(context);
        CongNhats = new CongNhatRepository(context);
        CongKys = new CongKyRepository(context);
    }

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}
