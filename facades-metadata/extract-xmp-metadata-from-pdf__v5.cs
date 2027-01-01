// Extract XMP Metadata from PDF
//
// Shows how to open a PDF, bind it to PdfXmpMetadata, retrieve the raw XMP packet and save it as an
// .xmp metadata file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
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
            // Instantiate the XMP metadata facade and bind the PDF
            using (PdfXmpMetadata xmp = new PdfXmpMetadata())
            {
                xmp.BindPdf(pdfPath);

                // Retrieve the raw XMP packet as a byte array
                byte[] packet = xmp.GetXmpMetadata();

                // Write the packet to an external .xmp file
                File.WriteAllBytes(metadataPath, packet);

                Console.WriteLine($"XMP metadata saved to '{metadataPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error extracting XMP metadata: {ex.Message}");
        }
    }
}
