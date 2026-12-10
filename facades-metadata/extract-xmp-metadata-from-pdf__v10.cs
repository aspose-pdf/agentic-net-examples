// Extract XMP Metadata from PDF
//
// Demonstrates how to bind a PDF file to the PdfXmpMetadata facade, read XMP properties (title,
// creator, description) using TryGetValue, and write the values to a text file.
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
        const string pdfPath = "DetailsB.pdf";
        const string outputPath = "DetailsB_Meta.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind the XMP metadata handler to the PDF file
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(pdfPath);

        // Retrieve three XMP metadata properties using TryGetValue
        string title = GetXmpString(xmp, "dc:title");
        string creator = GetXmpString(xmp, "dc:creator");
        string description = GetXmpString(xmp, "dc:description");

        // Write the retrieved values to a text file
        try
        {
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine($"Title: {title}");
                writer.WriteLine($"Creator: {creator}");
                writer.WriteLine($"Description: {description}");
            }
            Console.WriteLine($"Metadata written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error writing metadata: {ex.Message}");
        }

        // Release resources
        xmp.Close();
    }

    // Helper to safely extract a string value from XMP metadata
    static string GetXmpString(PdfXmpMetadata xmp, string key)
    {
        // XmpValue lives in the Aspose.Pdf namespace (not Facades)
        if (xmp.TryGetValue(key, out XmpValue value))
            return value?.ToStringValue() ?? string.Empty;
        return string.Empty;
    }
}
