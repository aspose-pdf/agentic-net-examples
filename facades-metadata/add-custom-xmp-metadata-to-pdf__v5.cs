// Add Custom XMP Metadata to PDF and Export
//
// Shows how to load a PDF, bind XMP metadata, register a custom namespace, add custom XMP
// properties, enumerate them, and export the raw XMP packet to an external file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputMetadataPath = "metadata.xmp";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Bind XMP metadata to the loaded PDF.
            var xmp = new PdfXmpMetadata();
            xmp.BindPdf(pdfDoc);

            // Register a custom namespace (prefix "ex") and add custom properties.
            const string prefix = "ex";
            const string nsUri = "http://example.com/customns/";
            xmp.RegisterNamespaceURI(prefix, nsUri);
            xmp.Add($"{prefix}:AuthorInfo", new XmpValue("John Doe"));
            xmp.Add($"{prefix}:Project",    new XmpValue("Aspose PDF Demo"));
            xmp.Add($"{prefix}:Version",    new XmpValue("1.0"));

            // Enumerate and display all custom XMP properties.
            Console.WriteLine("Custom XMP Properties:");
            foreach (var key in xmp.Keys.Where(k => k.StartsWith(prefix + ":")))
            {
                if (xmp.TryGetValue(key, out XmpValue value))
                {
                    Console.WriteLine($"  {key} = {value.ToStringValue()}");
                }
            }

            // Export the raw XMP packet to an external file.
            byte[] packet = xmp.GetXmpMetadata();
            File.WriteAllBytes(outputMetadataPath, packet);
            Console.WriteLine($"XMP metadata exported to '{outputMetadataPath}'.");

            // Clean up.
            xmp.Close();
        }
    }
}
