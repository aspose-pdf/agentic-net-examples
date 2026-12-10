// Add XMP Metadata to PDF using Aspose.Pdf.Facades
//
// Shows how to bind a PDF, register the Dublin Core namespace, set common XMP properties (title,
// creator, description, subject) and save the document with the new metadata.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output_with_xmp.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF file to the XMP metadata handler
        using (var xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPath);

            // Register Dublin Core namespace with prefix "dc"
            const string dcPrefix = "dc";
            const string dcUri = "http://purl.org/dc/elements/1.1/";
            xmp.RegisterNamespaceURI(dcPrefix, dcUri);

            // Helper to add or replace a property in the XMP packet
            void Set(string name, string value)
            {
                string key = $"{dcPrefix}:{name}"; // e.g. "dc:title"
                if (xmp.Contains(key))
                {
                    xmp.Remove(key);
                }
                xmp.Add(key, new XmpValue(value));
            }

            // Title
            Set("title", "Sample PDF Document");
            // Creator
            Set("creator", "John Doe");
            // Description
            Set("description", "Demonstration of XMP metadata using Aspose.Pdf.Facades.");
            // Subject / Keywords (comma‑separated)
            Set("subject", "Aspose, PDF, XMP");

            // Save the PDF with the new XMP metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with XMP metadata to '{outputPath}'.");
    }
}
