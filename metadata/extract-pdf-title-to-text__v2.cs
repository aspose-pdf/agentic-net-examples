// Extract PDF Title Metadata to Text File
//
// Shows how to load a PDF with Aspose.Pdf, read the document's Title metadata, and write it to a
// plain text file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string txtPath = "Title.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load PDF within a using block for proper disposal
        using (Document doc = new Document(pdfPath))
        {
            // Retrieve the Title from the document's metadata
            string title = doc.Info.Title ?? string.Empty;

            // Write the title to a text file
            File.WriteAllText(txtPath, title);
        }

        Console.WriteLine($"Title extracted to '{txtPath}'.");
    }
}