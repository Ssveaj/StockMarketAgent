

using Core.Interfaces;
using Core.Models;
using iText.Html2pdf;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Kernel.Geom;
using iText.IO.Font.Constants;

namespace Core.UseCases
{
    public class FileConversionUseCase : IFileConversionUseCase
    {
        public async Task<PdfConversionModel> ExecuteUseCaseAsync(string htmlContent)
        {
            if (string.IsNullOrEmpty(htmlContent))
            {
                throw new ArgumentException("htmlContent cannot be empty");
            }

            using var memoryStream = new MemoryStream();
            var properties = new ConverterProperties();
            HtmlConverter.ConvertToPdf(htmlContent, memoryStream, properties);
            return await CustomizePdfAsync(memoryStream);
        }

        public async Task<PdfConversionModel> CustomizePdfAsync(MemoryStream pdfFile)
        {
            try
            {
                var customizedPdf = new MemoryStream();
                PdfDocument pdfDoc = new PdfDocument( new PdfReader(new MemoryStream(pdfFile.ToArray())), new PdfWriter(customizedPdf));
                Document doc = new Document(pdfDoc);

                int totalPages = pdfDoc.GetNumberOfPages();
                for (int i = 1; i <= totalPages; i++)
                {
                    var page = pdfDoc.GetPage(i);
                    Rectangle size = page.GetPageSize();
                    PdfCanvas canvas = new PdfCanvas(page.NewContentStreamAfter(), page.GetResources(), pdfDoc);


                    canvas.SaveState();
                    canvas.SetFillColor(new DeviceRgb(13, 60, 85));
                    canvas.Rectangle(size.GetLeft(), size.GetTop() - 20, size.GetWidth(), 20);
                    canvas.Fill();
                    canvas.RestoreState();

                    canvas.SaveState();
                    canvas.SetFillColor(new DeviceRgb(13, 60, 85));
                    canvas.Rectangle(size.GetLeft(), size.GetBottom(), size.GetWidth(), 20);
                    canvas.Fill();
                    canvas.RestoreState();

                    canvas.BeginText();
                    canvas.SetFontAndSize(PdfFontFactory.CreateFont(StandardFonts.HELVETICA), 10);
                    canvas.SetFillColor(ColorConstants.WHITE);
                    float footerCenterX = size.GetLeft() + (size.GetWidth() / 2);
                    float textWidth = PdfFontFactory.CreateFont(StandardFonts.HELVETICA).GetWidth("StockMarket Analysis", 10);
                    canvas.MoveText(footerCenterX - (textWidth / 2), size.GetBottom() + 7);
                    canvas.ShowText("StockMarket Analysis");
                    canvas.EndText();

                    canvas.BeginText();
                    canvas.SetFontAndSize(PdfFontFactory.CreateFont(StandardFonts.HELVETICA), 10);
                    canvas.MoveText(size.GetRight() - 40, size.GetBottom() + 7);
                    canvas.ShowText($"{i}/{totalPages}");
                    canvas.EndText();
                }

                doc.Close();

                return new PdfConversionModel { PdfByte = customizedPdf.ToArray() };
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new();
            }
        }
    }
}
