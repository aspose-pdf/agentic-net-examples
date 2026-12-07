using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string movedPath = "moved_pages.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Open source PDF and create a new PDF to hold the moved pages
        using (Document source = new Document(sourcePath))
        using (Document target = new Document())
        {
            // Pages to move (process in descending order to avoid index shift)
            int[] pagesToMove = { 7, 5, 3 };

            foreach (int pageNum in pagesToMove)
            {
                // Retrieve the page from the source document
                Page page = source.Pages[pageNum];

                // Add a copy of the page to the target document
                target.Pages.Add(page);

                // Remove the original page from the source document
                source.Pages.Delete(pageNum);
            }

            // Save the modified source document (pages 3,5,7 have been removed)
            source.Save("source_updated.pdf");

            // Save the document containing the moved pages
            target.Save(movedPath);
        }

        Console.WriteLine("Pages moved and source document saved.");
    }
}
