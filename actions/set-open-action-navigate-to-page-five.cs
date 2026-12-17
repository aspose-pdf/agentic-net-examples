// Set PDF Open Action to Go to Page 5
//
// Shows how to load a PDF, create an XYZ explicit destination for page five, assign it as the
// document's open action using a GoToAction, and save the modified file.
//
// Aspose.PDF for .NET 26.12.0 example (Actions), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // required for XYZExplicitDestination, GoToAction

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create an XYZ explicit destination for page 5 (1‑based indexing)
            // left = 0, top = 0, zoom = 0 (default view)
            XYZExplicitDestination destination = new XYZExplicitDestination(5, 0, 0, 0);

            // Create a GoTo action that points to the destination
            GoToAction openAction = new GoToAction(destination);

            // Assign the action as the document's open action
            doc.OpenAction = openAction;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with open action to '{outputPath}'.");
    }
}
