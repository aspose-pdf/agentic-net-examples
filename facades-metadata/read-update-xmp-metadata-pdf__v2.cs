// Update PDF XMP Metadata and Add Custom Property
//
// Loads a PDF, reads any existing XMP metadata, registers a custom namespace, adds a new custom
// property, and saves the PDF with the updated XMP packet.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf.Facades;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "MinutesB.pdf";
        const string outputPath = "MinutesB_Updated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the XMP metadata facade
        using (var xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPath);

            // Retrieve existing XMP metadata as raw bytes and display it as a string (if any)
            byte[] rawXmp = xmp.GetXmpMetadata();
            string existingXmp = rawXmp != null && rawXmp.Length > 0
                ? Encoding.UTF8.GetString(rawXmp).Trim('\0', '\uFEFF', '\r', '\n', ' ')
                : string.Empty;
            Console.WriteLine("Existing XMP metadata:");
            Console.WriteLine(existingXmp);

            // Register a custom namespace (adjust the URI as needed)
            const string prefix = "my";
            const string uri = "http://example.com/my";
            xmp.RegisterNamespaceURI(prefix, uri);

            // Add a new custom property. Use the fully‑qualified name "prefix:PropertyName".
            string propertyName = $"{prefix}:newProperty";
            string propertyValue = "Updated by Aspose.Pdf";

            // If the property already exists, remove it first to avoid duplicates.
            if (xmp.Contains(propertyName))
                xmp.Remove(propertyName);

            xmp.Add(propertyName, new XmpValue(propertyValue));

            // Save the updated PDF. The XMP packet is written automatically.
            xmp.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
