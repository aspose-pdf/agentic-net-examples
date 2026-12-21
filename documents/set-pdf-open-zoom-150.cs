// Set PDF OpenAction Zoom to 150%
//
// The example creates a new PDF, adds a blank page, and sets the document's OpenAction to a
// GoToAction with an XYZ explicit destination that opens the document at 150% zoom. The PDF is then
// saved as Zoomed1_5.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        // Create a new PDF document inside a using block for proper disposal
        using (Document doc = new Document())
        {
            // Add a blank page (required for the destination)
            Page page = doc.Pages.Add();

            // Define a GoToAction with an XYZ explicit destination.
            // Parameters: page, left (X), top (Y), zoom factor.
            // Zoom factor set to 1.5 (150%).
            doc.OpenAction = new GoToAction(
                new XYZExplicitDestination(page, 0, 0, 1.5)
            );

            // Save the PDF with the specified name.
            doc.Save("Zoomed1_5.pdf");
        }

        Console.WriteLine("PDF created with OpenAction zoom factor 1.5.");
    }
}