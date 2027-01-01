// Add Custom XMP Metadata to PDF
//
// Shows how to bind a PDF to PdfXmpMetadata, register a custom namespace, add and read XMP metadata
// entries, and save the PDF with the new metadata.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf; // for XmpValue

class Program
{
    static void Main()
    {
        const string inputPath  = "CatalogB.pdf";
        const string outputPath = "CatalogB_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the PDF file to the XMP metadata handler
            var xmp = new PdfXmpMetadata();
            xmp.BindPdf(inputPath);

            // Register a custom namespace for our entries (any URI works)
            const string prefix = "ex";
            const string uri    = "http://example.com/ns/";
            xmp.RegisterNamespaceURI(prefix, uri);

            // Add three XMP metadata entries (key = "prefix:Name")
            xmp.Add($"{prefix}:Author",          new XmpValue("John Doe"));
            xmp.Add($"{prefix}:Title",           new XmpValue("Sample Catalog B"));
            xmp.Add($"{prefix}:CustomProperty",  new XmpValue("CustomValue123"));

            // Retrieve and display the added entries
            string author = GetValue(xmp, $"{prefix}:Author");
            string title  = GetValue(xmp, $"{prefix}:Title");
            string custom = GetValue(xmp, $"{prefix}:CustomProperty");

            Console.WriteLine($"Author: {author}");
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"CustomProperty: {custom}");

            // Save the PDF with the new XMP metadata
            xmp.Save(outputPath);
            xmp.Close();
            Console.WriteLine($"PDF with XMP metadata saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // Helper to read a string value from XMP metadata safely
    private static string GetValue(PdfXmpMetadata xmp, string key)
    {
        if (xmp.TryGetValue(key, out XmpValue val))
            return val.ToStringValue();
        return string.Empty;
    }
}
