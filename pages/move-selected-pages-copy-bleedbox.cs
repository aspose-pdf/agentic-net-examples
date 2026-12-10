// Move Selected Pages and Copy BleedBox Between PDFs
//
// Shows how to move specific pages (3, 5, 7) from a source PDF to a destination PDF, copy each
// page's BleedBox rectangle, and save the modified documents.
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

        if (!File.Exists(sourcePath) || !File.Exists(destPath))
        {
            Console.Error.WriteLine("Source or destination file not found.");
            return;
        }

        // Pages to move (1‑based indexing)
        int[] pagesToMove = { 3, 5, 7 };
        // Sort descending to safely delete later without affecting remaining indices
        Array.Sort(pagesToMove);
        Array.Reverse(pagesToMove);

        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destPath))
        {
            // Copy each selected page to the destination and copy its BleedBox
            foreach (int srcPageNum in pagesToMove)
            {
                // Get the source page (pages are 1‑based)
                Page srcPage = sourceDoc.Pages[srcPageNum];

                // Add a copy of the source page to the destination document
                destDoc.Pages.Add(srcPage);

                // The newly added page is the last page in the destination
                Page destPage = destDoc.Pages[destDoc.Pages.Count];

                // Copy BleedBox rectangle from source to destination page
                // BleedBox is of type Aspose.Pdf.Rectangle; assign directly
                destPage.BleedBox = srcPage.BleedBox;
            }

            // After copying, delete the moved pages from the source document
            foreach (int srcPageNum in pagesToMove)
            {
                sourceDoc.Pages.Delete(srcPageNum);
            }

            // Save both documents
            sourceDoc.Save("source_modified.pdf");
            destDoc.Save("destination_modified.pdf");
        }

        Console.WriteLine("Pages moved and BleedBox copied successfully.");
    }
}