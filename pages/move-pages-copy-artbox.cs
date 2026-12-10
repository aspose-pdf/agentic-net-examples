// Move Pages and Copy ArtBox Between PDFs
//
// Demonstrates moving selected pages from a source PDF to a new PDF, copying each page's ArtBox
// rectangle, and saving both the modified source and the destination documents.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string destPath   = "destination.pdf";
        const string srcOutPath = "source_modified.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load source PDF and create an empty destination PDF
        using (Document srcDoc = new Document(sourcePath))
        using (Document destDoc = new Document())
        {
            // Move pages 1, 2, 3
            for (int i = 1; i <= 3; i++)
            {
                // Source page (1‑based indexing)
                Page srcPage = srcDoc.Pages[i];

                // Add a copy of the source page to the destination document
                destDoc.Pages.Add(srcPage);

                // The newly added page is the last page in the destination
                Page destPage = destDoc.Pages[destDoc.Pages.Count];

                // Copy the ArtBox rectangle from source to destination page
                // Use fully qualified type to avoid ambiguity
                destPage.ArtBox = new Aspose.Pdf.Rectangle(
                    srcPage.ArtBox.LLX,
                    srcPage.ArtBox.LLY,
                    srcPage.ArtBox.URX,
                    srcPage.ArtBox.URY);
            }

            // Delete the moved pages from the source document.
            // Delete in reverse order to keep indices valid.
            for (int i = 3; i >= 1; i--)
            {
                srcDoc.Pages.Delete(i);
            }

            // Save both documents
            destDoc.Save(destPath);          // PDF output
            srcDoc.Save(srcOutPath);         // PDF output
        }

        Console.WriteLine($"Pages moved and ArtBox copied. Destination saved to '{destPath}'. Source saved to '{srcOutPath}'.");
    }
}