// Add Custom XMP Metadata to PDF
//
// Shows how to bind a PDF to a PdfXmpMetadata object, register a custom namespace, add a custom XMP
// property, and save the updated PDF.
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
        const string inputPath  = "DocumentD.pdf";
        const string outputPath = "DocumentD_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create an instance of PdfXmpMetadata (does not implement IDisposable)
        var xmp = new PdfXmpMetadata();

        // Bind the existing PDF to the XMP metadata object
        xmp.BindPdf(inputPath);

        // Register a custom namespace (required for custom prefixes)
        xmp.RegisterNamespaceURI("custom", "http://example.com/custom");

        // Add or update a custom XMP property using Add and XmpValue
        xmp.Add("custom:MyProperty", new XmpValue("MyValue"));

        // Save the PDF with the new metadata
        xmp.Save(outputPath);

        Console.WriteLine($"Metadata added and saved to '{outputPath}'.");
    }
}
