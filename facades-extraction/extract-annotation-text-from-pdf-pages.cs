// Extract Annotations from Specific PDF Pages
//
// Shows how to load a PDF with Aspose.Pdf, iterate pages 10‑15, read each annotation's Contents,
// and write them to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "Pages10_15.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF document using the high‑level Document API (PdfExtractor no longer supports annotation extraction)
            Document pdfDocument = new Document(pdfPath);

            // Ensure the requested page range is within the document bounds
            int startPage = 10;
            int endPage   = 15;
            if (startPage > pdfDocument.Pages.Count)
            {
                Console.Error.WriteLine("Start page is beyond the number of pages in the document.");
                return;
            }
            endPage = Math.Min(endPage, pdfDocument.Pages.Count);

            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                // Iterate through the required pages and write each annotation's Contents to the text file
                for (int pageNumber = startPage; pageNumber <= endPage; pageNumber++)
                {
                    var page = pdfDocument.Pages[pageNumber];
                    foreach (var annotation in page.Annotations)
                    {
                        string content = annotation?.Contents ?? string.Empty;
                        writer.WriteLine(content);
                    }
                }
            }

            Console.WriteLine($"Annotations from pages {startPage}-{endPage} saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
