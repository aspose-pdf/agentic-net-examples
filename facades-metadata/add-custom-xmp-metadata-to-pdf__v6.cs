// Add Custom XMP Metadata to PDF
//
// Shows how to bind a PDF to XMP metadata, register a custom namespace, add a new XMP property, and
// save the updated PDF file.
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
        const string inputPath = "DocumentA.pdf";
        const string outputPath = "DocumentA_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to XMP metadata, add a new custom property, and save
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            // Load the PDF into the XMP metadata handler
            xmp.BindPdf(inputPath);

            // Define a custom namespace and property
            const string namespaceUri = "http://example.com/custom/";
            const string prefix = "ex"; // any short prefix you like
            const string propertyName = "MyProperty";
            const string propertyValue = "MyValue";

            // Register the custom namespace
            xmp.RegisterNamespaceURI(prefix, namespaceUri);

            // Add (or update) the custom XMP property using the "prefix:name" key
            // The value must be wrapped in an XmpValue instance
            xmp.Add($"{prefix}:{propertyName}", new XmpValue(propertyValue));

            // Save the PDF with the updated XMP metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"Metadata added and saved to '{outputPath}'.");
    }
}
