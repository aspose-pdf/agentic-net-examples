// Move Page and Transfer MediaBox Between PDFs
//
// Demonstrates moving page 5 from a source PDF to a destination PDF, copying the MediaBox from page
// 9, and saving both documents.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";      // PDF containing pages 5 and 9
        const string destPath   = "destination.pdf"; // PDF that will receive page 5

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load source PDF and create an empty destination PDF
        using (Document srcDoc = new Document(sourcePath))
        using (Document destDoc = new Document())
        {
            // Ensure the source has at least 9 pages (for MediaBox) and 5 pages (for the page to move)
            if (srcDoc.Pages.Count < 9)
            {
                Console.Error.WriteLine("Source PDF does not contain page 9.");
                return;
            }
            if (srcDoc.Pages.Count < 5)
            {
                Console.Error.WriteLine("Source PDF does not contain page 5.");
                return;
            }

            // 1. Capture MediaBox from page 9 (1‑based indexing)
            Rectangle mediaBoxFromPage9 = srcDoc.Pages[9].MediaBox;

            // 2. Get reference to page 5
            Page page5 = srcDoc.Pages[5];

            // 3. Insert page 5 into destination PDF (at the end)
            destDoc.Pages.Insert(destDoc.Pages.Count + 1, page5);

            // 4. Delete page 5 from the source PDF (original location)
            srcDoc.Pages.Delete(5);

            // 5. Assign the captured MediaBox to the moved page in destination PDF
            destDoc.Pages[destDoc.Pages.Count].MediaBox = mediaBoxFromPage9;

            // 6. Save both documents
            srcDoc.Save(sourcePath);   // source PDF now without page 5
            destDoc.Save(destPath);    // destination PDF with the moved page
        }

        Console.WriteLine($"Page 5 moved to '{destPath}' and its MediaBox set from page 9.");
        Console.WriteLine($"Source PDF updated and saved to '{sourcePath}'.");
    }
}