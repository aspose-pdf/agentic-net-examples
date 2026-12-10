// Update PDF Metadata (Author, Title, Keywords)
//
// Shows how to load a PDF with Aspose.Pdf, change the Author, Title, and Keywords metadata fields,
// and save the updated document to a new file.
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
        const string outputPath = "MultiInfoUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, update metadata, and save
        using (Document doc = new Document(inputPath))
        {
            // Update Author, Title, and Keywords together
            doc.Info.Author = "New Author Name";
            doc.Info.Title = "New Document Title";
            doc.Info.Keywords = "keyword1, keyword2, keyword3";

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Metadata updated and saved to '{outputPath}'.");
    }
}