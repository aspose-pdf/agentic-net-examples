// Append Empty Page and Copy BleedBox from Page 10
//
// Demonstrates how to add a new blank page to a PDF, copy the BleedBox rectangle from an existing
// page (page 10), and save the updated document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core PDF classes
using Aspose.Pdf.Drawing;      // For Rectangle (if needed, but we will fully qualify)

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Ensure deterministic disposal of the Document
        using (Document doc = new Document(inputPath))
        {
            // Verify that the source document has at least 10 pages
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("Document does not contain page 10.");
                return;
            }

            // Append a new empty page at the end of the document
            Page newPage = doc.Pages.Add();

            // Copy the BleedBox from page 10 to the newly added page
            // Aspose.Pdf uses 1‑based indexing, so page 10 is doc.Pages[10]
            Aspose.Pdf.Rectangle bleedFromPage10 = doc.Pages[10].BleedBox;
            newPage.BleedBox = bleedFromPage10;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}