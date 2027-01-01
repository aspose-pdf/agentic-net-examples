// Extract and Export PDF XMP Metadata
//
// Shows how to bind a PDF to the PdfXmpMetadata facade, retrieve the raw XMP packet, parse selected
// metadata fields, and write them to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string xmpFilePath = "metadata.xmp";
        const string exportPath = "metadata.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Bind the PDF to the XMP facade
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(pdfPath);

        // Extract the raw XMP packet and write it to a file (creates XMP metadata file)
        byte[] packet = xmp.GetXmpMetadata();
        File.WriteAllBytes(xmpFilePath, packet);

        // Convert the packet to a UTF‑8 string for XML parsing
        string xmpXml = Encoding.UTF8.GetString(packet);

        // Parse the XML to extract specific fields
        XDocument xmlDoc = XDocument.Parse(xmpXml);
        XNamespace dc = "http://purl.org/dc/elements/1.1/";
        XNamespace pdfNs = "http://ns.adobe.com/pdf/1.3/";

        string title = xmlDoc.Descendants(dc + "title").FirstOrDefault()?.Value ?? string.Empty;
        string creator = xmlDoc.Descendants(dc + "creator").FirstOrDefault()?.Value ?? string.Empty;
        string description = xmlDoc.Descendants(dc + "description").FirstOrDefault()?.Value ?? string.Empty;
        string pdfVersion = xmlDoc.Descendants(pdfNs + "PDFVersion").FirstOrDefault()?.Value ?? string.Empty;

        // Export selected metadata fields to a text file
        using (StreamWriter writer = new StreamWriter(exportPath, false))
        {
            writer.WriteLine($"Title: {title}");
            writer.WriteLine($"Creator: {creator}");
            writer.WriteLine($"Description: {description}");
            writer.WriteLine($"PDFVersion: {pdfVersion}");
        }

        Console.WriteLine($"Metadata exported to '{exportPath}'.");

        // Clean up the facade
        xmp.Close();
    }
}
