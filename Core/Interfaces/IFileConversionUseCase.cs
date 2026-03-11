
using Core.Models;

namespace Core.Interfaces
{
    public interface IFileConversionUseCase
    {
        Task<PdfConversionModel> ExecuteUseCaseAsync(string htmlContent);
        Task<PdfConversionModel> CustomizePdfAsync(MemoryStream pdfFile);
    }
}
