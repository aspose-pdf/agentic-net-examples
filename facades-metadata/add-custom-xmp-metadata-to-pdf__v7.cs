// Add Custom XMP Metadata to PDF
//
// Demonstrates how to bind a PDF to the XMP metadata handler, register a custom namespace, add a
// new XMP property, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "DocumentC.pdf";
        const string outputPath = "DocumentC_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the XMP metadata handler
        using (var xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPath);

            // Register a custom namespace (prefix can be any short name you like)
            const string namespaceUri = "http://example.com/ns/";
            const string prefix = "ex"; // chosen prefix for the custom namespace
            xmp.RegisterNamespaceURI(prefix, namespaceUri);

            // Add a custom XMP property using the registered prefix
            const string propertyName = "CustomProperty";
            const string propertyValue = "CustomValue";
            xmp.Add($"{prefix}:{propertyName}", new XmpValue(propertyValue));

            // Save the PDF with the updated metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"Metadata added and saved to '{outputPath}'.");
    }
}
