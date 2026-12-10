// Add Custom XMP Metadata to a PDF
//
// Demonstrates how to bind an existing PDF to the XMP metadata handler, register a custom
// namespace, add a new XMP property, and save the updated document.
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
        const string inputPath  = "DocumentE.pdf";
        const string outputPath = "DocumentE_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the existing PDF to the XMP metadata handler
            var xmp = new PdfXmpMetadata();
            xmp.BindPdf(inputPath);

            // Register a custom namespace (prefix "my")
            xmp.RegisterNamespaceURI("my", "http://example.com/ns");

            // Add a new custom XMP property using the Add method and XmpValue
            xmp.Add("my:CustomProperty", new XmpValue("CustomValue"));

            // Save the PDF with the updated XMP metadata
            xmp.Save(outputPath);
            xmp.Close();

            Console.WriteLine($"PDF saved with new XMP metadata to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
