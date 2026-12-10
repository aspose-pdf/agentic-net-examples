// Extract First Five Pages from PDF
//
// Demonstrates creating a new PDF document, copying up to the first five pages from an existing
// PDF, and saving the resulting subset.
//
// Aspose.PDF for .NET 26.11.0 example (Splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string outputPath = "subset.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the source PDF and create a new empty PDF document
        using (Document source = new Document(sourcePath))
        using (Document newDoc = new Document())
        {
            // Remove the default empty page that Aspose.Pdf creates
            if (newDoc.Pages.Count > 0)
                newDoc.Pages.Delete(1);

            // Determine how many pages we can copy (up to 5)
            int pagesToCopy = Math.Min(5, source.Pages.Count);

            // Add the first 'pagesToCopy' pages from the source to the new document
            for (int i = 1; i <= pagesToCopy; i++) // 1‑based indexing
            {
                newDoc.Pages.Add(source.Pages[i]);
            }

            // Save the subset PDF
            newDoc.Save(outputPath);
        }

        Console.WriteLine($"Subset PDF saved to '{outputPath}'.");
    }
}