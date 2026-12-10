// Extract XMP Metadata from PDF
//
// The example opens a PDF, binds it to a PdfXmpMetadata object, reads the XMP packet, parses the
// XML and writes selected metadata fields (title, creator, description, keywords, creator tool) to
// a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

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
        const string metadataOutputPath = "metadata.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Bind the PDF to the XMP metadata handler
        PdfXmpMetadata xmp = new PdfXmpMetadata();
        xmp.BindPdf(pdfPath);

        // Retrieve the raw XMP packet as a byte array and convert it to a UTF‑8 string
        byte[] xmpBytes = xmp.GetXmpMetadata();
        string xmpXml = Encoding.UTF8.GetString(xmpBytes);

        // Parse the XML
        XDocument xmpDoc = XDocument.Parse(xmpXml);

        // Helper to fetch a value from a given namespace and element name
        string GetValue(string ns, string localName)
        {
            XNamespace nsUri = ns;
            var element = xmpDoc.Root?.Descendants(nsUri + localName).FirstOrDefault();
            return element?.Value ?? string.Empty;
        }

        // Common XMP namespaces
        const string dc = "http://purl.org/dc/elements/1.1/";
        const string xmpNs = "http://ns.adobe.com/xap/1.0/";
        const string pdfNs = "http://ns.adobe.com/pdf/1.3/";

        // Retrieve specific fields
        string title = GetValue(dc, "title");
        string creator = GetValue(dc, "creator");
        string description = GetValue(dc, "description");
        string keywords = GetValue(pdfNs, "Keywords");
        string creatorTool = GetValue(xmpNs, "CreatorTool");

        // Build the output content
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Title: {title}");
        sb.AppendLine($"Creator: {creator}");
        sb.AppendLine($"Description: {description}");
        sb.AppendLine($"Keywords: {keywords}");
        sb.AppendLine($"CreatorTool: {creatorTool}");

        // Write metadata to a file
        File.WriteAllText(metadataOutputPath, sb.ToString());

        Console.WriteLine($"Metadata extracted to '{metadataOutputPath}'.");
    }
}
