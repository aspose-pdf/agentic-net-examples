// Set PDF OpenAction Zoom to 200% with GoToAction
//
// Demonstrates how to load a PDF, create a GoToAction with an XYZExplicitDestination that sets a
// 2.0 (200%) zoom factor, assign it as the document's OpenAction, and save the result.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // GoToAction and destination types live here

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Zoomed2.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page (required for GoToAction)
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("The PDF has no pages.");
                return;
            }

            // Create a GoToAction that points to the first page and set a zoom factor of 200% (2.0)
            GoToAction goTo = new GoToAction(doc.Pages[1])
            {
                Destination = new XYZExplicitDestination(doc.Pages[1], 0, 0, 2.0)
            };

            // Assign the action as the document's OpenAction
            doc.OpenAction = goTo;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with zoom factor 2.0 as '{outputPath}'.");
    }
}
