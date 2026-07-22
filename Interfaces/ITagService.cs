using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.ViewModels.Tags;

namespace TradinProJournal.Core.Interfaces
{
    public interface ITagService
    {
        Task<IEnumerable<TagViewModel>> GetAllTagsAsync(string userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<TagViewModel>> GetActiveTagsAsync(string userId, CancellationToken cancellationToken = default);
        Task<TagDetailViewModel?> GetTagDetailsAsync(int id, string userId, CancellationToken cancellationToken = default);
        Task<bool> TagNameExistsAsync(string userId, string name, int? excludeId = null, CancellationToken cancellationToken = default);
        Task<int> CreateTagAsync(TagCreateEditViewModel model, string userId, CancellationToken cancellationToken = default);
        Task UpdateTagAsync(TagCreateEditViewModel model, string userId, CancellationToken cancellationToken = default);
        Task DeleteTagAsync(int id, string userId, CancellationToken cancellationToken = default);
        Task ArchiveTagAsync(int id, string userId, CancellationToken cancellationToken = default);
    }
}