// Add Custom XMP Metadata to PDF using PdfXmpMetadata
//
// Shows how to load a PDF, bind it to a PdfXmpMetadata handler, register a namespace, add a new XMP
// property, and save the document with the updated metadata.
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
        const string inputPath = "DocumentB.pdf";
        const string outputPath = "DocumentB_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create an XMP metadata handler
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            // Bind the existing PDF document to the XMP handler
            xmp.BindPdf(inputPath);

            // Register the Dublin Core namespace (if not already present)
            const string dcPrefix = "dc";
            const string dcUri = "http://purl.org/dc/elements/1.1/";
            xmp.RegisterNamespaceURI(dcPrefix, dcUri);

            // Add a custom XMP property using the registered namespace
            // The Add method expects an XmpValue instance.
            xmp.Add($"{dcPrefix}:creator", new XmpValue("John Doe"));

            // Save the PDF with the updated XMP metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"Metadata added and saved to '{outputPath}'.");
    }
}
