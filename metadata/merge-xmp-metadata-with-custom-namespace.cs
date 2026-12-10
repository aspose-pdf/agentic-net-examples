// Merge XMP Metadata with Custom Namespace in PDF
//
// Demonstrates how to register a custom XML namespace, add a custom XMP property to an existing
// PDF, and save the document with the merged metadata using Aspose.Pdf.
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
        const string outputPath = "MergedMetadata.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Register custom namespace and add the custom property to the existing XMP metadata
            const string myNsPrefix = "myNs";
            const string myNsUri = "http://example.com/myNs/";
            doc.Metadata.RegisterNamespaceUri(myNsPrefix, myNsUri);
            doc.Metadata[$"{myNsPrefix}:status"] = "Approved";

            // Save PDF – the merged XMP metadata is persisted automatically
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved merged metadata PDF to '{outputPath}'.");
    }
}