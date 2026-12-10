// Insert Empty Page, Copy ArtBox, and Delete Source Page
//
// Demonstrates inserting a blank page at a specific index, copying the ArtBox rectangle from
// another page to the new page, deleting the original page, and saving both the original and
// modified PDFs.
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
        const string outputOriginal = "original_copy.pdf";
        const string outputModified = "modified.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Save an untouched copy of the original PDF (the "first" PDF to be saved)
        using (Document originalCopy = new Document(inputPath))
        {
            originalCopy.Save(outputOriginal);
        }

        // Load the document that will be modified
        using (Document doc = new Document(inputPath))
        {
            // Get a reference to the original source page (page 19, 1‑based index)
            Page sourcePage = doc.Pages[19];

            // Insert a new empty page at index 6 (pages are 1‑based). The overload without a Page argument creates a blank page.
            Page newPage = doc.Pages.Insert(6);

            // Copy the ArtBox rectangle from the source page to the newly inserted empty page
            newPage.ArtBox = sourcePage.ArtBox;

            // Delete the original source page. Use the page number (int) because Delete expects an int.
            // sourcePage.Number reflects the current page number after the insertion.
            doc.Pages.Delete(sourcePage.Number);

            // Save the modified document (the "second" PDF to be saved)
            doc.Save(outputModified);
        }

        Console.WriteLine($"Original copy saved to '{outputOriginal}'.");
        Console.WriteLine($"Modified PDF saved to '{outputModified}'.");
    }
}
