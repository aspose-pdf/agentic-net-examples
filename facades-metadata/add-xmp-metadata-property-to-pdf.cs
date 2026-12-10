// Add XMP Metadata Property to PDF
//
// Demonstrates how to bind an existing PDF, register a namespace, add a custom XMP metadata
// property, and save the updated document using the PdfXmpMetadata facade.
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
        const string inputPath = "DocumentB.pdf";
        const string outputPath = "DocumentB_Meta.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Use the PdfXmpMetadata facade to edit XMP metadata
        using (var xmp = new PdfXmpMetadata())
        {
            // Bind the existing PDF file
            xmp.BindPdf(inputPath);

            // Namespace URI for Dublin Core (dc) elements
            const string dcNamespace = "http://purl.org/dc/elements/1.1/";
            const string prefix = "dc";
            const string propertyName = "creator";
            const string propertyValue = "John Doe";

            // Register the namespace (no‑op if already registered)
            xmp.RegisterNamespaceURI(prefix, dcNamespace);

            // Build the qualified property key (e.g., "dc:creator")
            string qualifiedKey = $"{prefix}:{propertyName}";

            // If the property already exists, remove it before adding the new value
            if (xmp.Contains(qualifiedKey))
            {
                xmp.Remove(qualifiedKey);
            }

            // Add the custom XMP property using XmpValue
            xmp.Add(qualifiedKey, new XmpValue(propertyValue));

            // Save the PDF with the updated XMP metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"Metadata updated and saved to '{outputPath}'.");
    }
}
