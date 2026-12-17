// Set OpenAction to GoTo Page 12 with XYZ Destination
//
// Demonstrates loading a PDF, creating an XYZ explicit destination for page 12, assigning it as a
// GoToAction to the document's OpenAction, and saving the result.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 12 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("The document does not contain page 12.");
                return;
            }

            // Create an XYZ explicit destination pointing to page 12.
            // Parameters: page, left (X), top (Y), zoom factor.
            // Using 0 for left/top keeps the current view position; 1.0 for 100% zoom.
            XYZExplicitDestination destination = new XYZExplicitDestination(doc.Pages[12], 0, 0, 1.0);

            // Create a GoToAction that uses the destination.
            GoToAction goToAction = new GoToAction(destination);

            // Replace the document's OpenAction with the new GoToAction.
            doc.OpenAction = goToAction;

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with new OpenAction to '{outputPath}'.");
    }
}
