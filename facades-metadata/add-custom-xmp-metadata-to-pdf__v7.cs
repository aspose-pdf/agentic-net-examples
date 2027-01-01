// Add Custom XMP Metadata to PDF
//
// Shows how to load a PDF, bind it with the PdfXmpMetadata facade, register a custom namespace, add
// a new XMP property, and save the document with the updated metadata.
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
        const string inputPath = "DocumentC.pdf";
        const string outputPath = "DocumentC_Meta.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create the XMP metadata facade and bind the existing PDF
        using (var xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPath);

            // Register a custom namespace (prefix "ex")
            const string prefix = "ex";
            const string uri = "http://example.com/ns/";
            xmp.RegisterNamespaceURI(prefix, uri);

            // Add a new custom XMP property using the registered namespace
            xmp.Add($"{prefix}:MyCustomProperty", new XmpValue("MyValue"));

            // Save the PDF with the updated XMP metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with new metadata: {outputPath}");
    }
}