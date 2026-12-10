// Add Custom XMP Metadata to PDF
//
// Shows how to bind a PDF, register a custom XMP namespace, add and retrieve custom metadata
// entries, and save the updated PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf;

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

        // Register a custom namespace for our own properties (any prefix/URI you like)
        const string customPrefix = "ex";
        const string customUri = "http://example.com/custom/";
        xmp.RegisterNamespaceURI(customPrefix, customUri);

        // Add three XMP metadata entries using the custom namespace
        xmp.Add($"{customPrefix}:Author", new XmpValue("John Doe"));
        xmp.Add($"{customPrefix}:Title", new XmpValue("Catalog A"));
        xmp.Add($"{customPrefix}:CustomTag", new XmpValue("SampleValue"));

        // Retrieve the added entries
        string author = GetValue(xmp, $"{customPrefix}:Author");
        string title = GetValue(xmp, $"{customPrefix}:Title");
        string custom = GetValue(xmp, $"{customPrefix}:CustomTag");

        Console.WriteLine($"Author: {author}");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"CustomTag: {custom}");

        // Save the PDF with the updated XMP metadata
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
