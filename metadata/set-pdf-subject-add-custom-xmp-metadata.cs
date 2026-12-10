// Set PDF Subject and Add Custom XMP Metadata
//
// Demonstrates how to set the standard PDF Subject property and add a custom XMP metadata entry
// using Aspose.Pdf, then save the modified document.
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
        const string outputPath = "ClassifiedMetadata.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set the standard PDF subject property
            doc.Info.Subject = "Confidential";

            // Register a custom XMP namespace (URI can be any unique identifier)
            doc.Metadata.RegisterNamespaceUri("myNs", "http://example.com/myNs");

            // Add a custom XMP property within the new namespace
            doc.Metadata["myNs:classification"] = "Confidential";

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved with subject and XMP metadata to '{outputPath}'.");
    }
}
