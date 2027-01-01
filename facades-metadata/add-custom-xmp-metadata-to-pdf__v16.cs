// Add Two XMP Metadata Properties to a PDF
//
// Demonstrates how to bind an existing PDF, register a namespace, add two XMP metadata fields, and
// save the updated document using Aspose.Pdf.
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
        const string inputPath = "DocumentC.pdf";
        const string outputPath = "DocumentC_TwoMeta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Use the XMP metadata facade
            using (var xmp = new PdfXmpMetadata())
            {
                // Bind the existing PDF document
                xmp.BindPdf(inputPath);

                // Register the Dublin Core namespace (dc)
                xmp.RegisterNamespaceURI("dc", "http://purl.org/dc/elements/1.1/");

                // Add custom XMP properties using the Add method and XmpValue
                xmp.Add("dc:creator", new XmpValue("John Doe"));
                xmp.Add("dc:title", new XmpValue("Sample Document with Two XMP Properties"));

                // Save the PDF with the new metadata
                xmp.Save(outputPath);
                xmp.Close();
            }

            Console.WriteLine($"PDF saved with XMP metadata: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
