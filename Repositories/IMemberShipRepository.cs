using GYMSystem_Part03.Entites;
using System.Linq.Expressions;

namespace GYMSystem_Part03.Repositories
{
    public interface IMemberShipRepository
    {

        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> expression, CancellationToken ct = default);


    }
}
