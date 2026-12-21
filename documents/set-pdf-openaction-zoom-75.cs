// Set PDF Open Action Zoom to 75%
//
// Demonstrates how to load a PDF, assign a GoToAction with a 75% zoom factor as the document's
// OpenAction, and save the result.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // required for GoToAction and destination types

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";      // source PDF
        const string outputPath = "Zoomed075.pdf"; // destination PDF

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a GoToAction that points to the first page
            var goTo = new GoToAction();

            // Set the destination to the first page with a zoom factor of 75%
            // XYZExplicitDestination(page, left, top, zoom) – left/top can be 0 (default view origin)
            goTo.Destination = new XYZExplicitDestination(doc.Pages[1], 0, 0, 0.75);

            // Assign the action as the document's open action
            doc.OpenAction = goTo;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with zoom factor 0.75 to '{outputPath}'.");
    }
}
