// Create a PDF, add page, set OpenAction to GoToAction with XYZExplicitDestination (0,0) zoom 1.0,
// then save as DefaultZoom.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Actions and Destinations live here

class Program
{
    static void Main()
    {
        const string outputPath = "DefaultZoom.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page (first page)
            Page page = doc.Pages.Add();

            // Define a GoTo action with an XYZ explicit destination (0,0) and zoom 1.0
            GoToAction goTo = new GoToAction
            {
                Destination = new XYZExplicitDestination(page, 0, 0, 1.0)
            };

            // Set the document's open action to the defined GoTo action
            doc.OpenAction = goTo;

            // Save the PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}