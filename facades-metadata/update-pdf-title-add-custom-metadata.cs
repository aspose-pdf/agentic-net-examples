// Update PDF Title and Add Custom Metadata
//
// Shows how to load a PDF with Aspose.Pdf, modify the standard Title property, add a custom
// metadata entry, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "UpdatedTitleVersion.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document using the core Document API
        using (Document doc = new Document(inputPath))
        {
            // Modify the standard Title property
            doc.Info.Title = "New Title";

            // Add a custom metadata entry using the DocumentInfo indexer
            doc.Info["Version"] = "2.0";

            // Persist the changes to a new PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
