// LojaOnline.Infrastructure/Repositories/UnitOfWork.cs
using LojaOnline.Domain.Interfaces;
using LojaOnline.Infrastructure.Data;
using System.Threading;
using System.Threading.Tasks;

namespace LojaOnline.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}