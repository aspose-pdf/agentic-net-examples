// Create a PDF, add a page, insert a TextFragment, set document.OpenAction zoom to 1.8, and save as
// Zoomed1_8.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Annotations; // Required for GoToAction and other PDF actions

class Program
{
    static void Main()
    {
        // Output file name
        const string outputPath = "Zoomed1_8.pdf";

        // Ensure the output directory exists (handles cases where outputPath includes a folder)
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page (first page will be at index 1)
            doc.Pages.Add();

            // Retrieve the newly added page
            Page page = doc.Pages[1];

            // Create a TextFragment with desired content
            TextFragment fragment = new TextFragment("Hello, Aspose.Pdf!");

            // Add the TextFragment to the page's paragraph collection
            page.Paragraphs.Add(fragment);

            // Set the document's OpenAction to go to the first page with a zoom factor of 1.8
            // Use an XYZ explicit destination because GoToAction does not expose a Zoom property directly.
            doc.OpenAction = new GoToAction(new XYZExplicitDestination(page, 0, page.PageInfo.Height, 1.8));

            // Save the PDF document (PDF format is the default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}' with initial zoom 1.8.");
    }
}
