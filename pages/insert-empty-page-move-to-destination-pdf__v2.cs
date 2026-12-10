// Insert Empty Page and Transfer to Destination PDF
//
// Shows how to insert a blank page at a specific index in a PDF, move that page to another
// document, and save both the modified source and the new destination PDF.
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
        const string sourceOutput = "source_modified.pdf";
        const string destOutput   = "destination.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the source PDF and create an empty destination PDF.
        using (Document srcDoc = new Document(sourcePath))
        using (Document destDoc = new Document())
        {
            // Insert an empty page at index 9 (1‑based indexing).
            // After insertion, the new page becomes page 9.
            Page emptyPage = srcDoc.Pages.Insert(9);

            // Move the newly inserted page to the destination document.
            // Add a copy of page 9 to the destination.
            destDoc.Pages.Add(srcDoc.Pages[9]);

            // Remove the page from the source document (now at index 9).
            srcDoc.Pages.Delete(9);

            // Save both documents.
            srcDoc.Save(sourceOutput);
            destDoc.Save(destOutput);
        }

        Console.WriteLine($"Source saved as '{sourceOutput}'.");
        Console.WriteLine($"Destination saved as '{destOutput}'.");
    }
}