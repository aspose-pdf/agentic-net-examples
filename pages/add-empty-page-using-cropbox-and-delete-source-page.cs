// Add Empty Page Using CropBox and Delete Source Page
//
// Shows how to append an empty page, copy the CropBox from page 20, then delete the original page
// and save both the intermediate and final PDFs.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath      = "input.pdf";
        const string addedPagePath  = "added_page.pdf";
        const string finalPath      = "final.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the source PDF has at least 20 pages
            if (doc.Pages.Count < 20)
            {
                Console.Error.WriteLine("The document must contain at least 20 pages.");
                return;
            }

            // Add an empty page at the end of the document
            Page emptyPage = doc.Pages.Add();

            // Copy the CropBox from page 20 to the newly added empty page
            // Aspose.Pdf uses 1‑based indexing, so page 20 is accessed via Pages[20]
            emptyPage.CropBox = doc.Pages[20].CropBox;

            // Save the PDF after adding the empty page (first output)
            doc.Save(addedPagePath);
            Console.WriteLine($"PDF with added empty page saved to '{addedPagePath}'.");

            // Delete the original page 20 from the document
            doc.Pages.Delete(20);

            // Save the final PDF after removal (second output)
            doc.Save(finalPath);
            Console.WriteLine($"Final PDF after deleting page 20 saved to '{finalPath}'.");
        }
    }
}