// Export or Create XMP Metadata from PDF
//
// Loads a PDF, accesses its XMP metadata using PdfXmpMetadata, creates minimal metadata when none
// exists, and writes the XMP packet to an external XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // PdfXmpMetadata lives here

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";          // source PDF
        const string metadataPath = "metadata.xml"; // file to export XMP metadata

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Bind the XMP facade to the PDF file
        using (var xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(pdfPath);

            // Retrieve the raw XMP packet (byte[])
            byte[] rawPacket = xmp.GetXmpMetadata();

            // If the PDF does not contain XMP metadata, create a minimal packet
            if (rawPacket == null || rawPacket.Length == 0)
            {
                // Optional: register a custom namespace (e.g., Dublin Core)
                xmp.RegisterNamespaceURI("dc", "http://purl.org/dc/elements/1.1/");

                // Add a simple title property
                xmp.Add("dc:title", "Sample PDF");

                // Persist the new metadata back into the PDF (overwrite the original file)
                xmp.Save(pdfPath);

                // Refresh the packet after saving
                rawPacket = xmp.GetXmpMetadata();
            }

            // Export the (existing or newly created) XMP metadata to an external XML file
            string xml = Encoding.UTF8.GetString(rawPacket);
            File.WriteAllText(metadataPath, xml, Encoding.UTF8);

            Console.WriteLine($"XMP metadata exported to '{metadataPath}'.");
        }
    }
}
