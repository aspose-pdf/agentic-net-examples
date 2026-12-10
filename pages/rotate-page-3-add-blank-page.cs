// Rotate Page 3 and Add Blank Page to PDF
//
// Shows how to open a PDF with Aspose.Pdf, rotate the third page 90° clockwise, append a blank
// page, and save the modified document.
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
        const string outputPath = "RotateAdd3.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Rotate page 3 by 90 degrees clockwise.
            // Aspose.Pdf uses 1‑based page indexing.
            if (doc.Pages.Count >= 3)
            {
                // The Rotation enum provides on90, on180, on270 values.
                doc.Pages[3].Rotate = Rotation.on90;
            }
            else
            {
                Console.Error.WriteLine("The document has fewer than 3 pages; rotation skipped.");
            }

            // Add a new blank page at the end of the document.
            doc.Pages.Add();

            // Save the modified document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}'.");
    }
}
