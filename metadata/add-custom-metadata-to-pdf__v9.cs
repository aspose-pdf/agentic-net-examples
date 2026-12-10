// Add Custom Metadata to PDF
//
// Demonstrates inserting custom metadata entries under a custom prefix in a PDF and saving the
// updated file using Aspose.Pdf.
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
        const string outputPath = "MultipleCustomMetadata.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Insert custom metadata entries under the "custom" prefix using the DocumentInfo indexer
            doc.Info["custom:author"] = "John Doe";
            doc.Info["custom:reviewer"] = "Jane Smith";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with custom metadata to '{outputPath}'.");
    }
}