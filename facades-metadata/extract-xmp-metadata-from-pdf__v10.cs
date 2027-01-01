// Extract XMP Metadata from PDF
//
// Shows how to bind a PDF to PdfXmpMetadata, read specific XMP properties, and write the values to
// a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "DetailsB.pdf";
        const string txtPath = "DetailsB_Meta.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind the PDF file to the XMP metadata handler
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(pdfPath);

        // Helper to safely read a property; returns empty string if not present
        string ReadProperty(string key)
        {
            if (xmp.TryGetValue(key, out XmpValue value))
                return value.ToStringValue();
            return string.Empty;
        }

        // Retrieve three XMP metadata properties
        // Property names follow the XMP namespace prefixes (e.g., dc:title)
        string title      = ReadProperty("dc:title");
        string creator    = ReadProperty("dc:creator");
        string createDate = ReadProperty("xmp:CreateDate");

        // Write the extracted values to a text file
        using (var writer = new StreamWriter(txtPath))
        {
            writer.WriteLine($"Title: {title}");
            writer.WriteLine($"Creator: {creator}");
            writer.WriteLine($"CreateDate: {createDate}");
        }

        Console.WriteLine($"Metadata extracted to '{txtPath}'.");
    }
}
