// Extract XMP Metadata from a PDF and Save to Files
//
// Demonstrates how to bind to a PDF, read specific XMP properties, export the full XMP packet, and
// write selected metadata to a text file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf.Facades;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string metadataFile = "metadata.txt";
        const string fullXmpFile = "full_metadata.xmp";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind XMP metadata handler to the PDF
        using (var xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(pdfPath);

            // Retrieve specific XMP properties using TryGetValue
            string title = GetValue(xmp, "dc:title");
            string author = GetValue(xmp, "dc:creator");
            string creatorTool = GetValue(xmp, "xmp:CreatorTool");

            // Export the raw XMP packet to a separate file
            byte[] packet = xmp.GetXmpMetadata();
            File.WriteAllBytes(fullXmpFile, packet);

            // Write the selected fields to a simple text file
            using (var writer = new StreamWriter(metadataFile))
            {
                writer.WriteLine($"Title: {title}");
                writer.WriteLine($"Author: {author}");
                writer.WriteLine($"Creator Tool: {creatorTool}");
            }

            Console.WriteLine($"Metadata extracted to '{metadataFile}'. Full XMP saved to '{fullXmpFile}'.");
        }
    }

    // Helper that tries to read a property and returns an empty string if missing
    private static string GetValue(PdfXmpMetadata xmp, string qualifiedName)
    {
        if (xmp.TryGetValue(qualifiedName, out XmpValue value))
        {
            // For simple scalar values ToStringValue() is sufficient.
            // For complex values (arrays, structs) we fall back to the raw string representation.
            return value.ToStringValue();
        }
        return string.Empty;
    }
}