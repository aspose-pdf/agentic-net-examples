// Extract Text from Each PDF Page to Separate Files
//
// Demonstrates how to bind a PDF to Aspose.Pdf.Facades.PdfExtractor, extract text page by page, and
// save each page's content into its own .txt file.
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
        const string outputDir = "ExtractedPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Get the total number of pages using PdfFileInfo (PdfExtractor has no GetPageCount)
        int pageCount;
        using (var info = new PdfFileInfo(inputPdf))
        {
            pageCount = info.NumberOfPages;
        }

        // PdfExtractor implements IDisposable – wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Bind the source PDF file once
            extractor.BindPdf(inputPdf);

            // Iterate through each page and save its text to a separate file
            for (int page = 1; page <= pageCount; page++)
            {
                // Define the page range (single page)
                extractor.StartPage = page;
                extractor.EndPage   = page;

                // Extract text for the defined range (required before calling GetText)
                extractor.ExtractText();

                // GetText writes the extracted text to a stream – use a MemoryStream and read it back as a string
                string pageText;
                using (var ms = new MemoryStream())
                {
                    extractor.GetText(ms); // writes text to the stream
                    ms.Position = 0;       // rewind for reading
                    using (var reader = new StreamReader(ms, Encoding.UTF8))
                    {
                        pageText = reader.ReadToEnd();
                    }
                }

                // Build the output file name: Page1.txt, Page2.txt, ...
                string outPath = Path.Combine(outputDir, $"Page{page}.txt");

                // Write the extracted text to the file
                File.WriteAllText(outPath, pageText);
            }
        }

        Console.WriteLine($"Text extracted to folder: {outputDir}");
    }
}
