using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.ViewModels.Tags;

namespace TradinProJournal.Core.Interfaces.Services
{
    public interface ITagService
    {
        Task<IEnumerable<TagViewModel>> GetAllTagsAsync(string userId, CancellationToken cancellationToken = default);

        Task<IEnumerable<TagViewModel>> GetActiveTagsAsync(string userId, CancellationToken cancellationToken = default);

        Task<TagViewModel?> GetTagDetailsAsync(int id, string userId, CancellationToken cancellationToken = default);

        Task<bool> TagNameExistsAsync(string userId, string name, int? excludeId = null, CancellationToken cancellationToken = default);

        Task<int> CreateTagAsync(TagCreateEditViewModel model, string userId, CancellationToken cancellationToken = default);

        Task UpdateTagAsync(TagCreateEditViewModel model, string userId, CancellationToken cancellationToken = default);

        Task ToggleTagStatusAsync(int id, string userId, CancellationToken cancellationToken = default);

        Task DeleteTagAsync(int id, string userId, CancellationToken cancellationToken = default);

        Task<TagCreateEditViewModel?> GetTagForEditAsync(int id, string userId, CancellationToken cancellationToken = default);
    }
}