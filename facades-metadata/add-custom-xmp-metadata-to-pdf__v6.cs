// Add Custom XMP Metadata to PDF
//
// Loads a PDF, binds its existing XMP metadata, registers a custom namespace, adds a new XMP
// property, and saves the updated document.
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
        const string inputPath = "DocumentA.pdf";
        const string outputPath = "DocumentA_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Bind the existing XMP metadata from the PDF file
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);

        // Register a custom namespace (prefix → URI). The prefix must be used in the property key.
        xmp.RegisterNamespaceURI("my", "http://example.com/ns");

        // Add a custom XMP property. Use XmpValue to wrap the string value.
        xmp.Add("my:CustomProperty", new XmpValue("CustomValue"));

        // Save the PDF with the updated XMP packet
        xmp.Save(outputPath);
        xmp.Close();

        Console.WriteLine($"Metadata updated and saved to '{outputPath}'.");
    }
}
