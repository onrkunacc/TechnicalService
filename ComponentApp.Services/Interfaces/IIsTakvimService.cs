using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IIsTakvimService
    {
        Task<List<IsTakvimGorev>> GetAllAsync(DateTime? start, DateTime? end);
        Task<IsTakvimGorev?> GetByIdAsync(int id);

        Task<int> CreateAsync(IsTakvimGorev gorev);
        Task UpdateAsync(IsTakvimGorev gorev);
        Task DeleteAsync(int id);
        Task<List<IsTakvimGorev>> GetRangeAsync(DateTime start, DateTime end);
        Task<List<int>> GetMentionedUserIdsAsync(int taskId);
        Task SetMentionsAsync(int taskId, List<int> mentionedUserIds, int mentionedByUserId);
    }
}
