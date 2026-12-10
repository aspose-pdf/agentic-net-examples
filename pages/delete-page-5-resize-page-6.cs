// Delete Page 5 and Resize Page 6 in PDF
//
// Shows how to remove a specific page from a PDF and change the dimensions of another page using
// Aspose.Pdf.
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
        const string outputPath = "DeleteResize6.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 5 pages before attempting deletion
            if (doc.Pages.Count >= 5)
            {
                // Delete page 5 (1‑based indexing)
                doc.Pages.Delete(5);
            }
            else
            {
                Console.Error.WriteLine("Document does not contain page 5 to delete.");
            }

            // After deletion, change the size of page 6 if it exists
            if (doc.Pages.Count >= 6)
            {
                // Set page size to 595 x 842 points (A4 size)
                // Using SetPageSize method which updates both width and height
                doc.Pages[6].SetPageSize(595, 842);
            }
            else
            {
                Console.Error.WriteLine("Document does not contain page 6 to resize.");
            }

            // Save the modified document as PDF (default format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}