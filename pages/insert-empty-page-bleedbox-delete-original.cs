// Insert Empty Page with BleedBox and Delete Original Page
//
// Loads a PDF, copies the BleedBox from page 27, inserts a blank page at index 3 with that
// BleedBox, removes the original page 27 (now at index 28), and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 27 pages
            if (doc.Pages.Count < 27)
            {
                Console.Error.WriteLine("Document does not contain 27 pages.");
                return;
            }

            // Capture the BleedBox from the original page 27
            Aspose.Pdf.Rectangle bleedBox = doc.Pages[27].BleedBox;

            // Insert an empty page at index 3 (1‑based indexing). The overload without a Page argument creates a blank page.
            Page insertedPage = doc.Pages.Insert(3);
            // Assign the captured BleedBox to the newly inserted page
            insertedPage.BleedBox = bleedBox;

            // After insertion, the original page 27 has shifted to index 28; delete that page.
            doc.Pages.Delete(28);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF processed and saved to '{outputPath}'.");
    }
}
