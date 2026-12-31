// Extract Per-Page Text from PDF using PdfExtractor
//
// Shows how to use Aspose.Pdf.Facades.PdfExtractor to extract text from each page of a PDF and
// write each page's text to separate files in a "PageTexts" subdirectory.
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
        const string inputPdf = "input.pdf";
        const string outputDir = "PageTexts";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output subdirectory exists
        Directory.CreateDirectory(outputDir);

        // Get total page count via PdfFileInfo (PdfExtractor has no GetPageCount)
        int pageCount;
        using (var info = new PdfFileInfo(inputPdf))
        {
            pageCount = info.NumberOfPages;
        }

        // PdfExtractor implements IDisposable – wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Load the PDF document once – we will change the page range for each iteration
            extractor.BindPdf(inputPdf);

            // Iterate through each page and write its text to a separate file
            for (int page = 1; page <= pageCount; page++)
            {
                // Set the range to a single page
                extractor.StartPage = page;
                extractor.EndPage   = page;

                // Enable text extraction for the selected page
                extractor.ExtractText();

                // Retrieve text for the current page – GetText writes to a stream, not returns a string
                string pageText;
                using (var textStream = new MemoryStream())
                {
                    extractor.GetText(textStream); // writes extracted text to the stream
                    textStream.Position = 0;
                    // Convert the stream bytes to a string (UTF‑8 is the default for Aspose.Pdf)
                    pageText = new StreamReader(textStream, Encoding.UTF8).ReadToEnd();
                }

                // Define the output file path (e.g., PageTexts/Page_1.txt)
                string outPath = Path.Combine(outputDir, $"Page_{page}.txt");

                // Write the extracted text to the file (handle possible null)
                File.WriteAllText(outPath, pageText ?? string.Empty);
            }
        }

        Console.WriteLine($"Per‑page text extraction completed. Files saved in '{outputDir}'.");
    }
}
