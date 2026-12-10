// Add Two XMP Metadata Properties to PDF
//
// Shows how to bind an existing PDF to the PdfXmpMetadata facade, register a namespace, add two XMP
// metadata entries, and save the updated file.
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
        const string inputPath = "DocumentD.pdf";
        const string outputPath = "DocumentD_TwoMeta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the XMP metadata facade and bind the existing PDF
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPath);

            // Register the Dublin Core namespace (prefix "dc")
            xmp.RegisterNamespaceURI("dc", "http://purl.org/dc/elements/1.1/");

            // Add two custom XMP metadata properties using the registered namespace
            xmp.Add("dc:creator", new XmpValue("John Doe"));
            xmp.Add("dc:description", new XmpValue("Sample PDF with two XMP metadata entries"));

            // Save the PDF with the new XMP metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with XMP metadata to '{outputPath}'.");
    }
}
