// Set PDF Open Action to GoTo Page 3 with XYZ Destination
//
// Demonstrates loading a PDF, creating an XYZ explicit destination for page three, assigning it as
// the document's open action via a GoToAction, and saving the result.
//
// Aspose.PDF for .NET 26.12.0 example (Actions), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // GoToAction and XYZExplicitDestination live here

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create an explicit XYZ destination on page 3 (1‑based index)
            // left = 0, top = 0, zoom = 1.0 (default view)
            XYZExplicitDestination destination = new XYZExplicitDestination(doc.Pages[3], 0, 0, 1.0);

            // Set the document's open action to a GoToAction that uses the destination
            doc.OpenAction = new GoToAction(destination);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with open action to page 3: {outputPath}");
    }
}
