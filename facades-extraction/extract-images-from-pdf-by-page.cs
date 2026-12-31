// Extract Images from PDF Pages and Save as PNG
//
// Shows how to use Aspose.Pdf.Facades.PdfExtractor to extract every image from each page of a PDF
// and save them as PNG files named with the page and image indices.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Get total number of pages using PdfFileInfo (Aspose.Pdf.Facades).
        var pdfInfo = new PdfFileInfo(inputPdf);
        int pageCount = pdfInfo.NumberOfPages;
        pdfInfo.Close();

        // Iterate through each page and extract its images.
        for (int page = 1; page <= pageCount; page++)
        {
            using (var extractor = new PdfExtractor())
            {
                extractor.BindPdf(inputPdf);
                // Restrict extraction to the current page.
                extractor.StartPage = page;
                extractor.EndPage   = page;
                // Ensure images defined in resources are also extracted.
                extractor.ExtractImageMode = ExtractImageMode.DefinedInResources;
                extractor.ExtractImage();

                int imgIndex = 1;
                while (extractor.HasNextImage())
                {
                    // Build a filename that includes page number and image index.
                    string fileName = $"page_{page}_image_{imgIndex}.png";
                    // Save the image as PNG regardless of its original format.
                    extractor.GetNextImage(fileName, ImageFormat.Png);
                    Console.WriteLine($"Saved {fileName}");
                    imgIndex++;
                }
            }
        }
    }
}
