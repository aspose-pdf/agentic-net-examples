// Extract XMP Metadata from PDF
//
// Demonstrates how to load a PDF with Aspose.Pdf, retrieve its XMP metadata using the
// PdfXmpMetadata facade, and save the metadata to a separate file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "metadata.xmp";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Create the XMP metadata facade
            PdfXmpMetadata xmp = new PdfXmpMetadata();

            // Load the PDF document
            xmp.BindPdf(inputPath);

            // Retrieve the XMP metadata as a byte array
            byte[] xmpBytes = xmp.GetXmpMetadata();

            // Convert the byte array to a UTF‑8 string (empty string if null)
            string xmpData = xmpBytes != null ? Encoding.UTF8.GetString(xmpBytes) : string.Empty;

            // Save the metadata to a file
            File.WriteAllText(outputPath, xmpData);

            Console.WriteLine($"XMP metadata saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
