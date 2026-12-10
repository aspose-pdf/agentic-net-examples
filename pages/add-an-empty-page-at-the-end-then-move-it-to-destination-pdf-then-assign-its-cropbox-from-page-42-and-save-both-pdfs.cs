// Add An Empty Page At The End Then Move It To Destination Pdf Then Assign Its Cropbox From Page 42
// And Save Both Pdfs
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // for Rectangle if needed (optional)

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string destPath   = "destination.pdf";
        const string sourceOut  = "source_modified.pdf";
        const string destOut    = "destination_modified.pdf";

        if (!File.Exists(sourcePath) || !File.Exists(destPath))
        {
            Console.Error.WriteLine("Source or destination PDF not found.");
            return;
        }

        // Load both documents inside using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destPath))
        {
            // Ensure the source has at least 42 pages
            if (sourceDoc.Pages.Count < 42)
            {
                Console.Error.WriteLine("Source PDF must contain at least 42 pages.");
                return;
            }

            // 1. Add an empty page at the end of the source document
            sourceDoc.Pages.Add(); // adds a blank page
            int emptyPageIndex = sourceDoc.Pages.Count; // 1‑based index of the new page
            Page emptyPage = sourceDoc.Pages[emptyPageIndex];

            // 2. Copy CropBox from page 42 to the new empty page
            Page page42 = sourceDoc.Pages[42];
            // CropBox is a Rectangle; create a new instance to avoid reference sharing
            emptyPage.CropBox = new Aspose.Pdf.Rectangle(
                page42.CropBox.LLX,
                page42.CropBox.LLY,
                page42.CropBox.URX,
                page42.CropBox.URY);

            // 3. Move the empty page to the destination document
            // Adding the page copies it into the destination
            destDoc.Pages.Add(emptyPage);
            // Remove the page from the source (now it's the last page)
            sourceDoc.Pages.Delete(emptyPageIndex);

            // 4. Save both PDFs
            sourceDoc.Save(sourceOut); // saves the source without the moved page
            destDoc.Save(destOut);     // saves the destination with the new page
        }

        Console.WriteLine($"Source saved as '{sourceOut}'.");
        Console.WriteLine($"Destination saved as '{destOut}'.");
    }
}