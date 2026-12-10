// Add Custom XMP Metadata to PDF
//
// Shows how to bind a PDF to PdfXmpMetadata, register a custom namespace, add a new XMP property,
// and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf; // XmpValue resides in Aspose.Pdf namespace

class Program
{
    static void Main()
    {
        const string inputPath = "DocumentD.pdf";
        const string outputPath = "DocumentD_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the XMP metadata handler and add a custom property
        using (var xmp = new PdfXmpMetadata())
        {
            // Load the PDF
            xmp.BindPdf(inputPath);

            // Register a custom namespace (prefix can be any short string)
            const string prefix = "ex";
            const string customNamespace = "http://example.com/custom/";
            xmp.RegisterNamespaceURI(prefix, customNamespace);

            // Add the custom property using the registered prefix
            // XmpValue is defined in the Aspose.Pdf namespace, not Facades
            xmp.Add($"{prefix}:MyProperty", new Aspose.Pdf.XmpValue("MyValue"));

            // Save the PDF with the new XMP metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"Metadata added and saved to '{outputPath}'.");
    }
}
