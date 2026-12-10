// Add Custom XMP Metadata to PDF using PdfXmpMetadata
//
// Shows how to bind a PDF with the PdfXmpMetadata facade, register a custom namespace, add or
// replace a custom XMP property, and save the document with the new metadata.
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
        const string inputPath = "DocumentJ.pdf";
        const string outputPath = "DocumentJ_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Use the PdfXmpMetadata facade to work with XMP metadata
        using (var xmp = new PdfXmpMetadata())
        {
            // Bind the existing PDF file
            xmp.BindPdf(inputPath);

            // Register a custom namespace for the new property
            const string prefix = "ex";
            const string uri = "http://example.com/custom";
            xmp.RegisterNamespaceURI(prefix, uri);

            // Add (or replace) a custom XMP property
            string key = $"{prefix}:CustomProperty";
            if (xmp.Contains(key))
                xmp.Remove(key);
            xmp.Add(key, new XmpValue("CustomValue"));

            // Save the PDF with the updated metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"Metadata updated and saved to '{outputPath}'.");
    }
}
