// Add Two XMP Metadata Properties to PDF
//
// Shows how to load a PDF, bind it to a PdfXmpMetadata facade, register a custom namespace, add two
// XMP metadata properties, and save the updated file.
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
        const string inputPath  = "DocumentE.pdf";
        const string outputPath = "DocumentE_TwoMeta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfXmpMetadata is a facade class for handling XMP metadata.
            // It implements IDisposable, so we wrap it in a using block.
            using (PdfXmpMetadata xmp = new PdfXmpMetadata())
            {
                // Bind the existing PDF file to the XMP metadata object.
                xmp.BindPdf(inputPath);

                // Register a custom namespace for our custom properties.
                xmp.RegisterNamespaceURI("ex", "http://example.com/ns/");

                // Add two custom XMP properties using the Add method and XmpValue.
                xmp.Add("ex:Creator", new XmpValue("John Doe"));
                xmp.Add("ex:Title",   new XmpValue("Sample Document with Two XMP Properties"));

                // Save the PDF with the new metadata.
                xmp.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with XMP metadata to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
