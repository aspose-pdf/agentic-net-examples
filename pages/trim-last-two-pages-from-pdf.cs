// Trim Last Two Pages from PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, removing the last two pages, and saving the result as
// a new file.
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
        const string outputPath = "TrimLastTwo.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            int pageCount = doc.Pages.Count;
            if (pageCount <= 2)
            {
                Console.Error.WriteLine("Document has two or fewer pages; cannot delete last two pages.");
                return;
            }

            // Delete the last two pages. Delete from the highest index downwards
            // because the Pages collection is 1‑based and removing a page shifts
            // the indices of the remaining pages.
            for (int i = pageCount; i > pageCount - 2; i--)
            {
                doc.Pages.Delete(i);
            }

            doc.Save(outputPath);
        }

        Console.WriteLine($"Trimmed PDF saved as '{outputPath}'.");
    }
}
