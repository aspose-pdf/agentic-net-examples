// Add Custom XMP Metadata to a PDF
//
// Demonstrates how to bind an existing PDF, register a custom namespace, add two XMP metadata
// properties, and save the document with the new metadata using Aspose.Pdf facades.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // PdfXmpMetadata and XmpValue live here

class Program
{
    static void Main()
    {
        const string inputPath = "DocumentD.pdf";
        const string outputPath = "DocumentD_TwoMeta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create XMP metadata facade and bind the existing PDF.
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);

        // Register a custom namespace for our properties.
        const string prefix = "ex"; // any prefix you like
        const string uri = "http://example.com/custom/";
        xmp.RegisterNamespaceURI(prefix, uri);

        // Add custom properties using the registered namespace.
        xmp.Add($"{prefix}:CustomProperty1", new XmpValue("Value1"));
        xmp.Add($"{prefix}:CustomProperty2", new XmpValue("Value2"));

        // Save the PDF with the new XMP metadata.
        xmp.Save(outputPath);
        xmp.Close();

        Console.WriteLine($"PDF saved with XMP metadata to '{outputPath}'.");
    }
}
