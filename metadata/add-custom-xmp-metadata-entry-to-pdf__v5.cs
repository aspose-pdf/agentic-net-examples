// Add Custom XMP Metadata Entry to PDF
//
// Shows how to register a custom XMP namespace, add a version property to a PDF's metadata, and
// save the updated document.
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
        const string outputPath = "VersionMetadata.pdf";

        // Create a minimal PDF if the source does not exist
        if (!File.Exists(inputPath))
        {
            using (var emptyDoc = new Document())
            {
                emptyDoc.Pages.Add(); // add a blank page
                emptyDoc.Save(inputPath);
            }
        }

        // Load the PDF, add a custom XMP entry, and save
        using (var doc = new Document(inputPath))
        {
            const string nsPrefix = "myNs";
            const string nsUri = "http://example.com/myNs";

            // Register the custom namespace and add the property using the core Metadata API
            doc.Metadata.RegisterNamespaceUri(nsPrefix, nsUri);
            doc.Metadata[$"{nsPrefix}:version"] = "1.0";

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with custom XMP entry to '{outputPath}'.");
    }
}
