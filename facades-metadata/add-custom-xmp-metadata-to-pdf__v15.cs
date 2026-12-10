// Add Custom XMP Metadata to PDF
//
// Shows how to bind a PDF to a PdfXmpMetadata object, register a custom namespace, add two custom
// XMP properties, and save the updated file.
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
        const string inputPath  = "DocumentB.pdf";
        const string outputPath = "DocumentB_TwoMeta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create XMP metadata handler and bind it to the PDF file
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);

        // Register a custom namespace (prefix "ex") for our custom properties
        xmp.RegisterNamespaceURI("ex", "http://example.com/ns/");

        // Add two custom XMP properties using the registered namespace
        xmp.Add("ex:Author", new XmpValue("John Doe"));
        xmp.Add("ex:Description", new XmpValue("Sample PDF with added XMP metadata"));

        // Save the PDF with the new metadata
        xmp.Save(outputPath);
        xmp.Close();

        Console.WriteLine($"PDF saved with XMP metadata to '{outputPath}'.");
    }
}
