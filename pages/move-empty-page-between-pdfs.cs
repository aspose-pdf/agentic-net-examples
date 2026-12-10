// Move an Empty Page Between PDFs
//
// Demonstrates how to append an empty page to a source PDF, transfer it to another PDF, and save
// both documents using Aspose.Pdf.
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
        const string destPath   = "dest.pdf";
        const string sourceOut  = "source_modified.pdf";
        const string destOut    = "dest_modified.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the source PDF and create an empty destination PDF
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document())
        {
            // Append an empty page to the source document
            Page emptyPage = sourceDoc.Pages.Add(); // 1‑based indexing, page is now the last page

            // Move the newly added page to the destination document
            destDoc.Pages.Add(emptyPage);          // copies the page into destination
            sourceDoc.Pages.Delete(sourceDoc.Pages.Count); // remove it from source

            // Save both documents
            sourceDoc.Save(sourceOut);
            destDoc.Save(destOut);
        }

        Console.WriteLine("Empty page moved and both PDFs saved.");
    }
}