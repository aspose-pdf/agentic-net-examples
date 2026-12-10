// Add Custom XMP Metadata to PDF and Export
//
// Demonstrates how to bind a PDF, register a custom XMP namespace, add custom properties, enumerate
// all entries, and export the raw XMP packet to an external file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string xmpOutputPath = "metadata.xmp";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Bind the XMP metadata handler to the PDF file
        using (var xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPdfPath);

            // Register a custom namespace (prefix -> URI)
            const string prefix = "ex";
            const string nsUri = "http://example.com/ns/custom/";
            xmp.RegisterNamespaceURI(prefix, nsUri);

            // Add custom XMP properties using the registered prefix
            xmp.Add($"{prefix}:Author", new XmpValue("John Doe"));
            xmp.Add($"{prefix}:Project", new XmpValue("Aspose PDF Demo"));
            xmp.Add($"{prefix}:Version", new XmpValue("1.0"));

            // Enumerate all XMP entries (built‑in + custom) and display them
            Console.WriteLine("XMP entries:");
            foreach (string key in xmp.Keys)
            {
                if (xmp.TryGetValue(key, out XmpValue value))
                {
                    Console.WriteLine($"{key} = {value.ToStringValue()}");
                }
            }

            // Save the PDF with the updated XMP metadata (overwrites the source file)
            xmp.Save(inputPdfPath);

            // Export the raw XMP packet to an external .xmp file
            byte[] rawPacket = xmp.GetXmpMetadata();
            File.WriteAllBytes(xmpOutputPath, rawPacket);
            Console.WriteLine($"Raw XMP metadata exported to '{xmpOutputPath}'.");
        }
    }
}
