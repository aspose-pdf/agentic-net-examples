// Add Custom XMP Metadata to PDF
//
// Demonstrates how to bind a PDF to the XMP metadata handler, register a custom namespace, add a
// new XMP property, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "DocumentI.pdf";
        const string outputPath = "DocumentI_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Bind the PDF to the XMP metadata handler, modify metadata, and save.
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            // Load the PDF into the XMP metadata object.
            xmp.BindPdf(inputPath);

            // Register a custom namespace (choose any URI you like).
            const string prefix = "ex";
            const string uri = "http://example.com/customns/";
            xmp.RegisterNamespaceURI(prefix, uri);

            // Add a new custom XMP property using the qualified name.
            string qualifiedName = $"{prefix}:MyCustomProperty";
            xmp.Add(qualifiedName, new XmpValue("MyCustomValue"));

            // Save the PDF with the updated metadata.
            xmp.Save(outputPath);
        }

        Console.WriteLine($"Metadata updated and saved to '{outputPath}'.");
    }
}
