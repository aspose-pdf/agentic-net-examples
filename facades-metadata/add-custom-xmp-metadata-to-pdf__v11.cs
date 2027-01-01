// Add Custom XMP Metadata to PDF
//
// Shows how to bind a PDF with PdfXmpMetadata, register a custom namespace, add a new XMP property,
// and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "DocumentG.pdf";
        const string outputPath = "DocumentG_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF, modify XMP metadata, and save.
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            // Load the PDF into the XMP metadata handler.
            xmp.BindPdf(inputPath);

            // Define a custom namespace for the new property.
            const string customPrefix = "cust";
            const string customUri = "http://example.com/custom/";

            // Register the namespace (required for custom properties).
            xmp.RegisterNamespaceURI(customPrefix, customUri);

            // Add a new custom XMP property.
            // The Add method expects an XmpValue instance.
            xmp.Add($"{customPrefix}:MyProperty", new XmpValue("MyValue"));

            // Save the PDF with the updated XMP metadata.
            xmp.Save(outputPath);
        }

        Console.WriteLine($"Metadata added and saved to '{outputPath}'.");
    }
}
