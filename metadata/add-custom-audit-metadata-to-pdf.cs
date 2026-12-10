// Add Custom Audit Metadata to PDF
//
// Demonstrates how to add a custom metadata entry with an "audit" prefix to a PDF using Aspose.Pdf
// and save the modified document.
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
        const string outputPath = "AuditMetadataAdded.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add custom metadata with the "audit" prefix using the DocumentInfo indexer
            doc.Info["audit:reviewed"] = "true";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with audit metadata to '{outputPath}'.");
    }
}
