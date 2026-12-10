// Add Empty Page with BleedBox and Delete Source Page
//
// Shows how to copy the BleedBox from page 21, add an empty page with that BleedBox, then delete
// the original page and save both the intermediate and final PDFs.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string addedPath = "added_page.pdf";
        const string finalPath = "final.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the original PDF
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 21 pages
            if (doc.Pages.Count < 21)
            {
                Console.Error.WriteLine("Document contains fewer than 21 pages.");
                return;
            }

            // Retrieve the BleedBox from page 21
            Page sourcePage = doc.Pages[21];
            Aspose.Pdf.Rectangle bleedBox = sourcePage.BleedBox;

            // Add an empty page at the end of the document
            Page newPage = doc.Pages.Add();

            // Apply the copied BleedBox to the new page
            newPage.BleedBox = bleedBox;

            // Save the PDF after adding the empty page (before deletion)
            doc.Save(addedPath);
            Console.WriteLine($"PDF with added page saved to: {addedPath}");

            // Delete the original page 21
            doc.Pages.Delete(21);

            // Save the final PDF after removal of page 21
            doc.Save(finalPath);
            Console.WriteLine($"PDF after deleting page 21 saved to: {finalPath}");
        }
    }
}