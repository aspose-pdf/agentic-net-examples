// Add XMP Metadata to a PDF
//
// Demonstrates loading a PDF, registering a namespace, adding XMP metadata fields, and saving the
// updated document using the Aspose.Pdf.Facades PdfXmpMetadata class.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create the PdfXmpMetadata facade
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            // Load the source PDF (BindPdf accepts a file path, a Stream, or a MemoryStream)
            xmp.BindPdf(inputPath);

            // Register the Dublin Core namespace (used in the example XML)
            xmp.RegisterNamespaceURI("dc", "http://purl.org/dc/elements/1.1/");

            // Add the title and creator from the example XMP packet
            // The keys are "prefix:propertyName" – the prefix must be registered first.
            xmp.Add("dc:title",   new XmpValue("Sample PDF Title"));
            xmp.Add("dc:creator", new XmpValue("John Doe"));

            // Save the PDF with the new XMP metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with XMP metadata to '{outputPath}'.");
    }
}
