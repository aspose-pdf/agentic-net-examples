// Extract XMP Metadata from PDF
//
// Shows how to open a PDF file, retrieve its XMP metadata using the PdfXmpMetadata facade, and
// write the metadata to an external .xmp file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Path to the source PDF file
        const string inputPdfPath = "input.pdf";
        // Path where the extracted XMP metadata will be saved
        const string outputMetadataPath = "metadata.xmp";

        // Verify that the input PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Create an instance of the PdfXmpMetadata facade
            PdfXmpMetadata xmpFacade = new PdfXmpMetadata();

            // Retrieve the XMP metadata as a byte array
            byte[] xmpBytes = xmpFacade.GetXmpMetadata(inputPdfPath);

            // Convert the byte array to a UTF‑8 string (or use an empty string if null)
            string xmpData = xmpBytes != null ? Encoding.UTF8.GetString(xmpBytes) : string.Empty;

            // Write the metadata to the output file
            File.WriteAllText(outputMetadataPath, xmpData);

            Console.WriteLine($"XMP metadata extracted to '{outputMetadataPath}'.");
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
