using MstStateAPI.Models;

namespace MstStateAPI.Repository.Interface
{
    public interface IMstStateRepository
    {
        Task<IEnumerable<MstState>> GetAllAsync();
        Task<MstState> GetByIdAsync(long id);
        Task<long> AddAsync(MstState state);
        Task<int> UpdateAsync(MstState state);
        Task<int> DeleteAsync(long id);
    }
}
