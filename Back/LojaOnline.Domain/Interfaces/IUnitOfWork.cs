// LojaOnline.Domain/Interfaces/IUnitOfWork.cs
using System.Threading;
using System.Threading.Tasks;

namespace LojaOnline.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> CommitAsync(CancellationToken cancellationToken = default);
    }
}