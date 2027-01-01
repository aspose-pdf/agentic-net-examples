// Add XMP Metadata to a PDF Document
//
// Demonstrates how to bind a PDF file to the XMP metadata handler, register a namespace, add
// predefined Dublin Core metadata fields, and save the updated PDF using Aspose.Pdf.Facades.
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

        // Bind the PDF to the XMP metadata handler
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);

        // Register the Dublin Core namespace (dc) – required for dc:title, dc:creator, dc:description
        xmp.RegisterNamespaceURI("dc", "http://purl.org/dc/elements/1.1/");

        // Add predefined XMP values using the Add method and XmpValue wrapper
        xmp.Add("dc:title", new XmpValue("Sample PDF Title"));
        xmp.Add("dc:creator", new XmpValue("John Doe"));
        xmp.Add("dc:description", new XmpValue("This PDF contains sample XMP metadata."));

        // Save the PDF with the updated XMP metadata
        xmp.Save(outputPath);
        xmp.Close();

        Console.WriteLine($"PDF with XMP metadata saved to '{outputPath}'.");
    }
}
