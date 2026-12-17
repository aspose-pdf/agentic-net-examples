// Set OpenAction to GoTo Page 10 with XYZ Destination
//
// Demonstrates loading a PDF, creating a GoToAction with an XYZ explicit destination targeting page
// 10, assigning it to the document's OpenAction, and saving the result.
//
// Aspose.PDF for .NET 26.12.0 example (Actions), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 10 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("Document does not contain page 10.");
                return;
            }

            // Create a GoToAction that points to page 10 with an XYZ explicit destination.
            // XYZExplicitDestination(page, left, top, zoom) – using 0 for coordinates and zoom.
            GoToAction openAction = new GoToAction
            {
                Destination = new XYZExplicitDestination(doc.Pages[10], 0, 0, 0)
            };

            // Assign the action to the document's OpenAction property
            doc.OpenAction = openAction;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with OpenAction to '{outputPath}'.");
    }
}
