// Set PDF Document Properties (Creation Date, Modification Date, Keywords)
//
// Shows how to create a PDF with Aspose.Pdf, add a page, and set the document's creation date,
// modification date, and custom keywords before saving.
//
// Aspose.PDF for .NET 26.11.0 example (Document), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page (required for a valid PDF)
            doc.Pages.Add();

            // Set creation and modification dates
            doc.Info.CreationDate = DateTime.Now;
            doc.Info.ModDate = DateTime.Now;

            // Set custom keywords (comma‑separated string)
            doc.Info.Keywords = "sample, accessibility, Aspose.Pdf";

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}' with updated properties.");
    }
}