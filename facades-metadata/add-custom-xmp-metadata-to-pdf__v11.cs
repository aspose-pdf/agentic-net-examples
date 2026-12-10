// Add Custom XMP Metadata to PDF
//
// Shows how to bind a PDF to a PdfXmpMetadata object, register a custom namespace, add or replace
// an XMP property, and save the PDF with the new metadata.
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
        const string inputPath  = "DocumentG.pdf";
        const string outputPath = "DocumentG_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Bind the PDF file to a PdfXmpMetadata object
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);

        // Define a custom namespace and property to add
        const string customNamespace = "http://example.com/custom/";
        const string prefix          = "ex"; // any prefix you like
        const string propertyName    = "MyCustomProperty";
        const string propertyValue   = "MyValue";

        // Register the custom namespace
        xmp.RegisterNamespaceURI(prefix, customNamespace);

        // Add (or replace) the custom XMP property
        string qualifiedName = $"{prefix}:{propertyName}";
        if (xmp.Contains(qualifiedName))
        {
            xmp.Remove(qualifiedName);
        }
        xmp.Add(qualifiedName, new XmpValue(propertyValue));

        // Save the PDF with the updated metadata
        xmp.Save(outputPath);
        xmp.Close();

        Console.WriteLine($"Metadata added and saved to '{outputPath}'.");
    }
}
