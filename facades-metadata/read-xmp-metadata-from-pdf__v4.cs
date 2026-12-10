// Read XMP Metadata from PDF and Save to Text File
//
// The example shows how to bind a PDF to the PdfXmpMetadata facade, register a namespace, retrieve
// XMP properties such as title, creator, and description, and write the values to a text file.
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
        const string pdfPath = "DetailsA.pdf";
        const string outputPath = "DetailsA_Meta.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind the XMP metadata handler to the PDF file
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(pdfPath);

            // Register the Dublin Core namespace (optional – helps with custom keys)
            const string dcPrefix = "dc";
            const string dcUri = "http://purl.org/dc/elements/1.1/";
            xmp.RegisterNamespaceURI(dcPrefix, dcUri);

            // Retrieve three XMP properties (Title, Creator, Description)
            string title = GetXmpValue(xmp, $"{dcPrefix}:title");
            string creator = GetXmpValue(xmp, $"{dcPrefix}:creator");
            string description = GetXmpValue(xmp, $"{dcPrefix}:description");

            // Write the retrieved metadata to a text file
            try
            {
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    writer.WriteLine($"Title: {title}");
                    writer.WriteLine($"Creator: {creator}");
                    writer.WriteLine($"Description: {description}");
                }
                Console.WriteLine($"Metadata written to '{outputPath}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error writing file: {ex.Message}");
            }
        }
    }

    // Helper to safely read an XMP value; returns empty string if the key is missing.
    private static string GetXmpValue(PdfXmpMetadata xmp, string key)
    {
        if (xmp.TryGetValue(key, out XmpValue value))
        {
            // XmpValue can represent many types; ToStringValue() gives a readable string.
            return value.ToStringValue();
        }
        return string.Empty;
    }
}
