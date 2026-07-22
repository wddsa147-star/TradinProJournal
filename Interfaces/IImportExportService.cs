using System.IO;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.ViewModels.ImportExport;

namespace TradinProJournal.Core.Interfaces
{
    public interface IImportExportService
    {
        Task<byte[]> ExportTradesToCsvAsync(string userId, CancellationToken cancellationToken = default);
        Task<ImportResultViewModel> ImportTradesFromCsvAsync(Stream fileStream, string userId, CancellationToken cancellationToken = default);
    }
}