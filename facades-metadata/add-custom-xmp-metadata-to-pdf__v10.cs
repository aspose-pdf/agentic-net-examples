// Add Custom XMP Metadata to PDF
//
// Demonstrates how to bind a PDF to a PdfXmpMetadata object, register a custom namespace, add a new
// XMP property, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;   // PdfXmpMetadata resides here
using Aspose.Pdf;           // XmpValue resides here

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

        // Create an XMP metadata handler and bind it to the PDF
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);   // loads the PDF for metadata manipulation

        // Register a custom namespace (prefix "my")
        xmp.RegisterNamespaceURI("my", "http://example.com/ns/1.0/");

        // Add a new custom XMP property using the registered namespace.
        // The value must be wrapped in an XmpValue instance.
        xmp.Add("my:MyCustomProperty", new XmpValue("MyValue"));

        // Save the PDF with the updated XMP metadata
        xmp.Save(outputPath);
        xmp.Close();

        Console.WriteLine($"Metadata added and saved to '{outputPath}'.");
    }
}
