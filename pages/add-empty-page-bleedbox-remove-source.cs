// Add Empty Page with BleedBox and Remove Source Page
//
// Demonstrates how to append an empty page, copy the BleedBox from an existing page, delete the
// original page, and save the PDF at each step using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath          = "input.pdf";
        const string withNewPagePath    = "with_new_page.pdf";
        const string finalPath          = "final.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 39 pages
            if (doc.Pages.Count < 39)
            {
                Console.Error.WriteLine("Document does not contain page 39.");
                return;
            }

            // Get BleedBox from page 39 (1‑based indexing)
            Page sourcePage = doc.Pages[39];
            Aspose.Pdf.Rectangle bleedBox = sourcePage.BleedBox;

            // Add an empty page at the end
            Page newPage = doc.Pages.Add();

            // Copy the BleedBox to the new empty page
            newPage.BleedBox = bleedBox;

            // Save the PDF after adding the empty page (first output)
            doc.Save(withNewPagePath);
            Console.WriteLine($"Saved PDF with new page: {withNewPagePath}");

            // Delete the original page 39
            doc.Pages.Delete(39);

            // Save the final PDF after deletion (second output)
            doc.Save(finalPath);
            Console.WriteLine($"Saved final PDF after deleting page 39: {finalPath}");
        }
    }
}