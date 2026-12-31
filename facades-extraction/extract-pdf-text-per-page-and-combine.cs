// Extract Per‑Page PDF Text and Combine into One File
//
// Shows how to use Aspose.Pdf.Facades.PdfExtractor to extract text from each PDF page, save each
// page as a separate .txt file, and then concatenate all pages into a single text file.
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
        const string combinedPath = "CombinedPages.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the directory for per‑page text files exists
        Directory.CreateDirectory(outputDir);

        // Get total page count using PdfFileInfo (PdfExtractor has no GetPageCount)
        int pageCount;
        using (var info = new PdfFileInfo(inputPdf))
        {
            pageCount = info.NumberOfPages;
        }

        // Extract text from each page using PdfExtractor
        using (PdfExtractor extractor = new PdfExtractor())
        {
            extractor.BindPdf(inputPdf); // Load the PDF

            for (int i = 1; i <= pageCount; i++)
            {
                // Set the page range to a single page
                extractor.StartPage = i;
                extractor.EndPage   = i;

                // Prepare text extraction for the selected page
                extractor.ExtractText();

                // Get the extracted text for the current page via a stream (GetText has no parameter‑less overload)
                string pageText;
                using (var ms = new MemoryStream())
                {
                    extractor.GetText(ms); // write text to the stream
                    ms.Position = 0;       // rewind
                    using (var reader = new StreamReader(ms, Encoding.UTF8))
                    {
                        pageText = reader.ReadToEnd();
                    }
                }

                // Save the page text to an individual file
                string pageFile = Path.Combine(outputDir, $"Page_{i}.txt");
                File.WriteAllText(pageFile, pageText);
            }
        }

        // Concatenate all per‑page text files into a single file
        using (StreamWriter writer = new StreamWriter(combinedPath, false))
        {
            for (int page = 1; ; page++)
            {
                string pageFile = Path.Combine(outputDir, $"Page_{page}.txt");
                if (!File.Exists(pageFile))
                    break; // No more page files

                string content = File.ReadAllText(pageFile);
                writer.WriteLine(content);
            }
        }

        Console.WriteLine($"Combined text saved to '{combinedPath}'.");
    }
}
