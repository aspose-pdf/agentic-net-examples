// Add Custom XMP Metadata to PDF
//
// Loads a PDF, binds an XMP metadata handler, registers a custom namespace, adds two custom XMP
// properties, and saves the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf; // XmpValue, DefaultMetadataProperties

class Program
{
    static void Main()
    {
        const string inputPath = "DocumentB.pdf";
        const string outputPath = "DocumentB_TwoMeta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind XMP metadata handler to the PDF
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);

        // Register a custom namespace (prefix "ex")
        const string prefix = "ex";
        const string nsUri = "http://example.com/ns/";
        xmp.RegisterNamespaceURI(prefix, nsUri);

        // Add two custom XMP properties using the registered namespace
        xmp.Add($"{prefix}:FirstProperty", new XmpValue("FirstValue"));
        xmp.Add($"{prefix}:SecondProperty", new XmpValue("SecondValue"));

        // Save the PDF with the new metadata and release resources
        xmp.Save(outputPath);
        xmp.Close();

        Console.WriteLine($"PDF saved with metadata to '{outputPath}'.");
    }
}
