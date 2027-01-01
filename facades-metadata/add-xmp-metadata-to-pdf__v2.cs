// Add XMP Metadata to PDF using Aspose.Pdf Facade
//
// Shows how to load an existing PDF, create a PdfXmpMetadata facade, add Dublin Core XMP
// properties, and save the document with the updated metadata.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf;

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

        // Create the XMP metadata facade and bind it to the existing PDF
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPath);

            // Register the Dublin Core namespace (used in the sample XML)
            xmp.RegisterNamespaceURI("dc", "http://purl.org/dc/elements/1.1/");

            // Add custom properties – the facade does not accept raw XML, you must add
            // each property individually.  The key is "prefix:propertyName".
            xmp.Add("dc:title", new XmpValue("Sample PDF Title"));
            xmp.Add("dc:creator", new XmpValue("John Doe"));

            // (Optional) add some built‑in properties using the DefaultMetadataProperties enum
            // xmp.Add(DefaultMetadataProperties.CreatorTool, new XmpValue("Aspose.PDF Sample"));
            // xmp.Add(DefaultMetadataProperties.MetadataDate, new XmpValue(DateTime.UtcNow));

            // Save the PDF with the new XMP packet
            xmp.Save(outputPath);
        }

        Console.WriteLine($"PDF with XMP metadata saved to '{outputPath}'.");
    }
}
