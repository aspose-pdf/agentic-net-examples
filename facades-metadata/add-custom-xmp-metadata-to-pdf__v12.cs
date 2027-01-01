// Add Custom XMP Metadata to PDF
//
// Demonstrates how to bind a PDF to a PdfXmpMetadata object, register a custom namespace, add a new
// XMP property, and save the updated PDF.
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
        const string inputPath  = "DocumentH.pdf";
        const string outputPath = "DocumentH_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfXmpMetadata implements IDisposable – wrap it in a using block.
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            // Bind the existing PDF file to the XMP metadata object.
            xmp.BindPdf(inputPath);

            // Add a custom XMP property.
            // First register a custom namespace prefix.
            string customNamespace = "http://example.com/custom/";
            string prefix          = "ex"; // any short prefix you like
            string propertyName    = "MyProperty";
            string propertyValue   = "MyValue";

            xmp.RegisterNamespaceURI(prefix, customNamespace);
            // Use the "prefix:Name" syntax for the key and wrap the value in XmpValue.
            xmp.Add($"{prefix}:{propertyName}", new XmpValue(propertyValue));

            // Save the PDF with the updated XMP metadata.
            xmp.Save(outputPath);
        }

        Console.WriteLine($"Metadata added and saved to '{outputPath}'.");
    }
}
