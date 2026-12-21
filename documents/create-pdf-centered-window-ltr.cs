// Create a PDF, add a page, set document.CenterWindow true, set document.Direction LTR, and save as
// CenteredLTR.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            doc.Pages.Add();

            // Set the window to be centered when opened
            doc.CenterWindow = true;

            // Set the reading direction to left‑to‑right (use L2R enum value)
            doc.Direction = Direction.L2R;

            // Save the document
            doc.Save("CenteredLTR.pdf");
        }

        Console.WriteLine("PDF created and saved as 'CenteredLTR.pdf'.");
    }
}
