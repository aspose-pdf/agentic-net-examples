// Extract and Export XMP Metadata from PDF
//
// Demonstrates how to load a PDF, read its XMP metadata using the PdfXmpMetadata facade, and save
// the metadata to an external .xmp file.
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
        const string pdfPath = "input.pdf";
        const string metadataPath = "metadata.xmp";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Create an instance of PdfXmpMetadata (facade API)
            PdfXmpMetadata xmp = new PdfXmpMetadata();

            // Bind the PDF document to the XMP metadata object
            xmp.BindPdf(pdfPath);

            // Retrieve the XMP metadata as a byte array
            byte[] xmpBytes = xmp.GetXmpMetadata();

            if (xmpBytes == null || xmpBytes.Length == 0)
            {
                Console.WriteLine("The PDF does not contain any XMP metadata.");
            }
            else
            {
                // Convert the byte array to a UTF‑8 string for display or further processing
                string xmpXml = Encoding.UTF8.GetString(xmpBytes);

                // Export the XMP metadata to a separate file (either by writing the string or using the facade method)
                File.WriteAllText(metadataPath, xmpXml);
                // Alternatively you could call: xmp.SaveXmpMetadata(metadataPath);
                Console.WriteLine($"XMP metadata exported to '{metadataPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}
