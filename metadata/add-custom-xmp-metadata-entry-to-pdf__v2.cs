// Add Custom XMP Metadata Entry to PDF
//
// Demonstrates how to register a custom namespace and add a custom XMP property to a PDF using
// Aspose.Pdf, then save the modified document.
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
        const string outputPath = "ReviewerMetadata.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Register a custom namespace for the XMP entry
            // Prefix: myNs, URI can be any unique identifier
            doc.Metadata.RegisterNamespaceUri("myNs", "http://example.com/myNs/");

            // Add the custom XMP property: myNs:reviewer="Jane Doe"
            doc.Metadata["myNs:reviewer"] = "Jane Doe";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with custom XMP entry to '{outputPath}'.");
    }
}
