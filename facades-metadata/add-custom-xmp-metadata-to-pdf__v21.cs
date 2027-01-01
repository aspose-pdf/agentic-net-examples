// Add Custom XMP Metadata to PDF
//
// Shows how to bind a PDF to PdfXmpMetadata, register a custom namespace, add and read XMP metadata
// entries, and save the PDF with the new metadata.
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
        const string inputPath = "CatalogA.pdf";
        const string outputPath = "CatalogA_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the XMP metadata handler
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);

        // Register a custom namespace for our properties (any URI works)
        const string prefix = "my";
        const string uri = "http://example.com/my/";
        xmp.RegisterNamespaceURI(prefix, uri);

        // Add three custom XMP metadata entries
        xmp.Add($"{prefix}:Author", new XmpValue("John Doe"));
        xmp.Add($"{prefix}:Title", new XmpValue("Sample Catalog"));
        xmp.Add($"{prefix}:CustomProperty", new XmpValue("CustomValue"));

        // Retrieve and display the added entries
        string author = GetValue(xmp, $"{prefix}:Author");
        string title = GetValue(xmp, $"{prefix}:Title");
        string custom = GetValue(xmp, $"{prefix}:CustomProperty");

        Console.WriteLine($"Author: {author}");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"CustomProperty: {custom}");

        // Save the PDF with the new XMP metadata
        xmp.Save(outputPath);
        xmp.Close();
        Console.WriteLine($"Saved PDF with metadata to '{outputPath}'.");
    }

    // Helper to read a string value from PdfXmpMetadata safely
    private static string GetValue(PdfXmpMetadata xmp, string key)
    {
        if (xmp.TryGetValue(key, out XmpValue value))
            return value.ToStringValue();
        return string.Empty;
    }
}
