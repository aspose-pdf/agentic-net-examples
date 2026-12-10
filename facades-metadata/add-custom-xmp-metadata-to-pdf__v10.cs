// Add Custom XMP Metadata to PDF
//
// Demonstrates how to bind an existing PDF to the PdfXmpMetadata facade, register a custom
// namespace, add a new XMP property, and save the updated document.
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
        const string inputPath  = "DocumentF.pdf";
        const string outputPath = "DocumentF_Meta.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create the XMP metadata handler
        var xmp = new PdfXmpMetadata();

        // Bind the existing PDF file to the XMP handler
        xmp.BindPdf(inputPath);

        // Define a custom namespace and property to add
        string customNamespace = "http://example.com/customns/";
        string propertyName    = "CustomProperty";
        string propertyValue   = "MyValue";

        // Register the custom namespace with a prefix (e.g., "ex")
        string prefix = "ex";
        xmp.RegisterNamespaceURI(prefix, customNamespace);

        // Add the new XMP property using the "prefix:Name" key and an XmpValue
        xmp.Add($"{prefix}:{propertyName}", new XmpValue(propertyValue));

        // Save the PDF with the updated XMP metadata
        xmp.Save(outputPath);
        xmp.Close();

        Console.WriteLine($"XMP metadata added and saved to '{outputPath}'.");
    }
}
