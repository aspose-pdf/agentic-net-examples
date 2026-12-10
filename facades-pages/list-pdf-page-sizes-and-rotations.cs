// List PDF Page Sizes and Rotations
//
// Shows how to open a PDF with Aspose.Pdf, retrieve the total page count, and write each page's
// width, height, and rotation to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string txtPath = "page_info.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF using the high‑level Document API (facade API does not expose page info methods)
        Document doc = new Document(pdfPath);

        // Retrieve total number of pages (Document.Pages.Count is 1‑based)
        int pageCount = doc.Pages.Count;

        // Write page size and rotation information to a text file
        using (StreamWriter writer = new StreamWriter(txtPath))
        {
            writer.WriteLine($"Total pages: {pageCount}");
            for (int i = 1; i <= pageCount; i++)
            {
                // Each Page object provides size via PageInfo and rotation via the Rotate property
                Page page = doc.Pages[i];
                double width = page.PageInfo.Width;
                double height = page.PageInfo.Height;
                Rotation rotation = page.Rotate; // Rotation enum (e.g., Rotation.on90, Rotation.None)

                writer.WriteLine($"Page {i}: Width={width}, Height={height}, Rotation={rotation}");
            }
        }

        Console.WriteLine($"Page information written to '{txtPath}'.");
    }
}
