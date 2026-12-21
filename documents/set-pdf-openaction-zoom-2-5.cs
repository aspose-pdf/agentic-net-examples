// Set PDF OpenAction Zoom Factor Using GoToAction
//
// Demonstrates how to load a PDF, assign an OpenAction that opens the document at a 2.5× zoom level
// using a GoToAction with XYZExplicitDestination, and save the result.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // GoToAction, XYZExplicitDestination live here

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Zoomed2_5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a GoToAction that points to the first page with a zoom factor of 2.5
            // XYZExplicitDestination(page, left, top, zoom)
            GoToAction openAction = new GoToAction
            {
                Destination = new XYZExplicitDestination(doc.Pages[1], 0, 0, 2.5)
            };

            // Assign the action to the document's OpenAction property
            doc.OpenAction = openAction;

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved with zoom factor 2.5 to '{outputPath}'.");
    }
}
