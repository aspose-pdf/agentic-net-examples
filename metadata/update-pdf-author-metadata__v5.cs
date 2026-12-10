// Update PDF Author Metadata
//
// Demonstrates how to load a PDF with Aspose.Pdf, modify the Author metadata field, and save the
// updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "AuthorUpdated.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, update the Author metadata, and save the result
        using (Document doc = new Document(inputPath))
        {
            doc.Info.Author = "Alice Johnson";
            doc.Save(outputPath);
        }

        Console.WriteLine($"Author updated and saved to '{outputPath}'.");
    }
}