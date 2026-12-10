// Add Custom XMP Metadata to a PDF
//
// Demonstrates how to bind a PDF to the XMP metadata handler, register a custom namespace, add
// custom XMP properties, and save the PDF with the embedded metadata.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output_with_xmp.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF file to the XMP metadata handler
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);

        // Register a custom namespace (prefix -> URI)
        const string prefix = "my"; // choose any prefix you like
        const string uri    = "http://mycompany.com/ns/";
        xmp.RegisterNamespaceURI(prefix, uri);

        // Helper to add/replace a custom property safely
        void SetCustom(string key, string value)
        {
            // If the property already exists, remove it first to avoid duplicates
            if (xmp.Contains(key))
            {
                xmp.Remove(key);
            }
            xmp.Add(key, new XmpValue(value));
        }

        // Add custom XMP entries (key/value pairs)
        SetCustom($"{prefix}:Project", "AccessibilityEnhancement");
        SetCustom($"{prefix}:Author",  "John Doe");
        SetCustom($"{prefix}:Version", "1.0");

        // Save the PDF with the embedded XMP metadata
        xmp.Save(outputPath);
        xmp.Close();

        Console.WriteLine($"PDF saved with XMP metadata to '{outputPath}'.");
    }
}
