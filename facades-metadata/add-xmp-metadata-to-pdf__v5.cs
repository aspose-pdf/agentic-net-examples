// Add XMP Metadata to a PDF with PdfXmpMetadata
//
// Demonstrates loading a PDF, binding XMP metadata via the PdfXmpMetadata facade, adding two custom
// XMP properties, and saving the updated document.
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
        const string inputPath = "DocumentE.pdf";
        const string outputPath = "DocumentE_TwoMeta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the source PDF
        using (Document doc = new Document(inputPath))
        {
            // Bind XMP metadata to the loaded document via the facade
            using (PdfXmpMetadata xmp = new PdfXmpMetadata(doc))
            {
                // Register a namespace (Dublin Core in this example)
                xmp.RegisterNamespaceURI("dc", "http://purl.org/dc/elements/1.1/");

                // Add two custom XMP properties
                xmp.Add("dc:creator", new XmpValue("John Doe"));
                xmp.Add("dc:title",   new XmpValue("Sample Document with XMP"));

                // Save the PDF with the new metadata
                xmp.Save(outputPath);
            }
        }

        Console.WriteLine($"PDF with XMP metadata saved to '{outputPath}'.");
    }
}