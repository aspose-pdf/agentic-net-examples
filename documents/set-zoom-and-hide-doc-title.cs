// Set PDF Zoom Level and Hide Document Title
//
// The example loads a PDF, sets the OpenAction to display the first page at 100% zoom using a
// GoToAction, disables the viewer's document title display, and saves the result.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "ZoomedNoTitle.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Set the OpenAction to 100% zoom on the first page
            Page firstPage = doc.Pages[1]; // pages are 1‑based
            double top = firstPage.PageInfo.Height; // top coordinate (Y) for XYZ destination
            doc.OpenAction = new GoToAction(new XYZExplicitDestination(firstPage, 0, top, 1.0));

            // Disable the viewer's display of the document title
            doc.DisplayDocTitle = false;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}
