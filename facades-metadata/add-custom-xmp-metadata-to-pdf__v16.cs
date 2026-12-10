// Add Custom XMP Metadata to PDF
//
// Loads a PDF, registers a custom XMP namespace, adds two custom metadata properties, and saves the
// document with the updated XMP packet.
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
        const string inputPath = "DocumentC.pdf";
        const string outputPath = "DocumentC_TwoMeta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (PdfXmpMetadata xmp = new PdfXmpMetadata())
            {
                // Bind the PDF to the XMP handler.
                xmp.BindPdf(inputPath);

                // Register a custom namespace for the new properties.
                const string prefix = "my";
                const string uri = "http://example.com/ns/custom/";
                xmp.RegisterNamespaceURI(prefix, uri);

                // Add custom XMP metadata entries using the registered namespace.
                xmp.Add($"{prefix}:Author", new XmpValue("John Doe"));
                xmp.Add($"{prefix}:Description", new XmpValue("Sample PDF with two XMP metadata entries"));

                // Save the PDF with the updated XMP packet.
                xmp.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with XMP metadata: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
