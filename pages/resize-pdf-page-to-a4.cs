// Resize Specific PDF Page to A4 Size
//
// Shows how to open a PDF with Aspose.Pdf, change page 13 dimensions to A4 (595 × 842 points), and
// save the modified document as a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "A4Page.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least 13 pages (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 13)
                {
                    Console.Error.WriteLine("The document does not contain page 13.");
                    return;
                }

                // Get page 13
                Page page = doc.Pages[13];

                // Set the page size to A4 (595 x 842 points)
                page.PageInfo.Width  = 595;
                page.PageInfo.Height = 842;

                // Update the MediaBox (and CropBox for consistency)
                page.MediaBox = new Aspose.Pdf.Rectangle(0, 0, 595, 842);
                page.CropBox  = new Aspose.Pdf.Rectangle(0, 0, 595, 842);

                // Save the modified document
                doc.Save(outputPath);
            }

            Console.WriteLine($"Page 13 resized and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}