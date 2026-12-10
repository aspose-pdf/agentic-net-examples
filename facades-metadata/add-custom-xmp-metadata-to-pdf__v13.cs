// Add Custom XMP Metadata to PDF
//
// Shows how to bind a PDF to PdfXmpMetadata, register a custom namespace, add a new XMP property,
// and save the updated PDF file.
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
        const string inputPath = "DocumentI.pdf";
        const string outputPath = "DocumentI_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to an XMP metadata handler, add a custom property, and save.
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            // Load the PDF file into the XMP metadata object.
            xmp.BindPdf(inputPath);

            // Define a custom namespace and property.
            string prefix = "ex"; // any short prefix you like
            string namespaceUri = "http://example.com/custom/";
            string propertyName = "MyProperty";
            string propertyValue = "MyValue";

            // Register the custom namespace.
            xmp.RegisterNamespaceURI(prefix, namespaceUri);

            // Build the qualified name (prefix:name) used by the XMP API.
            string qualifiedName = $"{prefix}:{propertyName}";

            // If the property already exists, remove it before re‑adding (optional).
            if (xmp.Contains(qualifiedName))
            {
                xmp.Remove(qualifiedName);
            }

            // Add the new custom property.
            xmp.Add(qualifiedName, new XmpValue(propertyValue));

            // Save the PDF with the updated XMP metadata.
            xmp.Save(outputPath);
        }

        Console.WriteLine($"Metadata added and saved to '{outputPath}'.");
    }
}
