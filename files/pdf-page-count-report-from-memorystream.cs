// Create PDF Report Showing Page Count Using MemoryStream
//
// The example loads a PDF file into a MemoryStream, retrieves its total page count, and generates a
// new PDF that displays this count.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Path to the source PDF file
        const string sourcePath = "Sample54.pdf";
        // Path for the generated report PDF
        const string reportPath = "StreamCountReport.pdf";

        // Ensure the source file exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the source PDF into a MemoryStream
        using (FileStream fileStream = File.OpenRead(sourcePath))
        using (MemoryStream memoryStream = new MemoryStream())
        {
            fileStream.CopyTo(memoryStream);
            memoryStream.Position = 0; // reset to beginning

            // Open the PDF from the MemoryStream
            using (Document srcDoc = new Document(memoryStream))
            {
                // Retrieve the page count (Aspose.Pdf uses 1‑based indexing)
                int pageCount = srcDoc.Pages.Count;

                // Create a new PDF document for the report
                using (Document reportDoc = new Document())
                {
                    // Add a blank page
                    Page page = reportDoc.Pages.Add();

                    // Create a text fragment showing the page count
                    TextFragment tf = new TextFragment($"Page count: {pageCount}");
                    tf.TextState.FontSize = 14;
                    tf.TextState.Font = FontRepository.FindFont("Arial");
                    tf.Position = new Position(100, 700); // place near top-left

                    // Add the text fragment to the page
                    page.Paragraphs.Add(tf);

                    // Save the report PDF
                    reportDoc.Save(reportPath);
                }
            }
        }

        Console.WriteLine($"Report saved to '{reportPath}'.");
    }
}