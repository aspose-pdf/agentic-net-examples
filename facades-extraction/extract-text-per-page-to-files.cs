// Extract Text from Each PDF Page to Separate Files
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfExtractor to extract text from each page of a PDF
// and save it as individual Page_#.txt files.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "ExtractedPages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Get total number of pages using PdfFileInfo (PdfExtractor has no GetPageCount)
        int pageCount;
        using (var info = new PdfFileInfo(inputPdfPath))
        {
            pageCount = info.NumberOfPages;
        }

        // PdfExtractor implements IDisposable – wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Bind the source PDF once – we will change the page range for each iteration
            extractor.BindPdf(inputPdfPath);

            // Iterate through each page, retrieve its text and save to a file
            for (int pageNumber = 1; pageNumber <= pageCount; pageNumber++)
            {
                // Set the page range to the current page (1‑based indexing)
                extractor.StartPage = pageNumber;
                extractor.EndPage   = pageNumber;

                // Extract text for the selected page
                extractor.ExtractText();

                // Get the extracted text via a stream (GetText has no parameter‑less overload)
                string pageText;
                using (var textStream = new MemoryStream())
                {
                    extractor.GetText(textStream); // writes text to the stream
                    pageText = Encoding.UTF8.GetString(textStream.ToArray());
                }

                // Build the output file name: Page_#.txt
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.txt");

                // Write the extracted text to the file
                File.WriteAllText(outputPath, pageText);
            }
        }

        Console.WriteLine($"Text extracted to folder: {outputFolder}");
    }
}
