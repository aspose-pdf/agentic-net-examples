// Set PDF Subject and Add Custom XMP Property
//
// Demonstrates how to set the PDF document subject and add a custom XMP namespace/property using
// Aspose.Pdf, then save the updated file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";          // source PDF (replace as needed)
        const string outputPath = "BetaDocsMetadata.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set the standard PDF document subject
            doc.Info.Subject = "Beta Documentation";

            // Add a custom XMP namespace and property using the core Metadata API
            const string nsPrefix = "myNs";
            const string nsUri    = "http://example.com/myNs";

            // Register the custom namespace
            doc.Metadata.RegisterNamespaceUri(nsPrefix, nsUri);
            // Add the custom property myNs:category="BetaDocs"
            doc.Metadata[$"{nsPrefix}:category"] = "BetaDocs";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated metadata to '{outputPath}'.");
    }
}
