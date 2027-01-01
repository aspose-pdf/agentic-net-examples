// Add Custom XMP Metadata to PDF
//
// Shows how to load a PDF, register a custom XMP namespace, add custom XMP properties, enumerate
// all metadata entries, and save the PDF with the updated metadata.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the XMP metadata facade
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);

        // Register a custom namespace (prefix -> URI)
        const string customPrefix = "custom";
        const string customUri = "http://example.com/custom/";
        xmp.RegisterNamespaceURI(customPrefix, customUri);

        // Add custom XMP properties using the registered prefix
        // XmpValue lives in Aspose.Pdf (added via using Aspose.Pdf; above)
        xmp.Add($"{customPrefix}:Author",  new XmpValue("John Doe"));
        xmp.Add($"{customPrefix}:Project", new XmpValue("AsposeDemo"));
        xmp.Add($"{customPrefix}:Version", new XmpValue("1.0"));

        // Enumerate all XMP properties (standard + custom)
        Console.WriteLine("XMP Metadata:");
        foreach (string key in xmp.Keys)
        {
            if (xmp.TryGetValue(key, out XmpValue value))
            {
                Console.WriteLine($"{key} = {value.ToStringValue()}");
            }
        }

        // Save the PDF with the updated XMP metadata
        xmp.Save(outputPath);
        xmp.Close();
        Console.WriteLine($"PDF saved with XMP metadata to '{outputPath}'.");
    }
}
