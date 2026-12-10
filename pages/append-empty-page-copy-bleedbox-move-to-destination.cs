// Append Empty Page, Copy BleedBox, and Move Page Between PDFs
//
// Demonstrates adding an empty page to a PDF, copying the BleedBox from an existing page, moving
// that page to another PDF, and saving both documents.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath      = "source.pdf";
        const string sourceOutput    = "source_modified.pdf";
        const string destinationPath = "destination.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the source PDF
        using (Document srcDoc = new Document(sourcePath))
        {
            // Append an empty page at the end of the source document
            Page emptyPage = srcDoc.Pages.Add();

            // Copy BleedBox from page 6 (if it exists) to the new empty page
            if (srcDoc.Pages.Count >= 6)
            {
                // BleedBox is a Rectangle; copy its coordinates
                Aspose.Pdf.Rectangle bleed = srcDoc.Pages[6].BleedBox;
                emptyPage.BleedBox = new Aspose.Pdf.Rectangle(bleed.LLX, bleed.LLY, bleed.URX, bleed.URY);
            }

            // Create a new (empty) destination PDF
            using (Document destDoc = new Document())
            {
                // Move the newly created page from source to destination
                // First remove it from the source collection, then add it to the destination
                srcDoc.Pages.Remove(emptyPage);
                destDoc.Pages.Add(emptyPage);

                // Save both PDFs
                srcDoc.Save(sourceOutput);   // source PDF without the moved page
                destDoc.Save(destinationPath); // destination PDF containing the moved page
            }
        }

        Console.WriteLine("Operation completed successfully.");
    }
}