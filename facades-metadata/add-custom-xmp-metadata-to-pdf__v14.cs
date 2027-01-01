// Add Custom XMP Metadata to PDF
//
// Demonstrates how to bind XMP metadata to a PDF, register a custom namespace, add a new metadata
// property, and save the updated document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // PdfXmpMetadata lives here

class Program
{
    static void Main()
    {
        const string inputPath = "DocumentJ.pdf";
        const string outputPath = "DocumentJ_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind XMP metadata, add a custom property, and save.
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            // Load the PDF into the XMP handler.
            xmp.BindPdf(inputPath);

            // Define a custom namespace and property.
            string customNamespace = "http://example.com/custom/";
            string prefix = "cust";
            string propertyName = "CustomProperty";
            string propertyValue = "MyValue";

            // Register the custom namespace (optional but recommended).
            xmp.RegisterNamespaceURI(prefix, customNamespace);

            // Add the new XMP metadata property.
            // The Add method accepts a string value directly.
            xmp.Add($"{prefix}:{propertyName}", propertyValue);

            // Save the PDF with the updated XMP metadata.
            xmp.Save(outputPath);
            // No explicit Close() needed – the using statement disposes the object.
        }

        Console.WriteLine($"Metadata added and saved to '{outputPath}'.");
    }
}
