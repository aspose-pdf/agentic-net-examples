// Read and Update XMP Metadata in a PDF
//
// Shows how to bind a PDF to PdfXmpMetadata, retrieve existing XMP metadata, add a custom property
// under a custom namespace, and save the updated PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "MinutesA.pdf";
        const string outputPath = "MinutesA_Updated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Bind the PDF to the XMP metadata handler
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            // BindPdf accepts a file path or a Stream – use the path directly.
            xmp.BindPdf(inputPath);

            // -------------------------------------------------------------------
            // 1. Retrieve existing XMP metadata (raw packet) and display key/value pairs
            // -------------------------------------------------------------------
            byte[] rawPacket = xmp.GetXmpMetadata(); // returns byte[]
            string xmpXml = Encoding.UTF8.GetString(rawPacket);
            // Trim possible BOM/null characters that can appear at the start/end
            xmpXml = xmpXml.Trim('\0', '\uFEFF', '\r', '\n', ' ');

            XDocument doc = XDocument.Parse(xmpXml);
            Console.WriteLine("Existing XMP metadata (leaf elements):");
            foreach (XElement leaf in doc.Descendants().Where(e => !e.HasElements))
            {
                Console.WriteLine($"{leaf.Name.LocalName}: {leaf.Value}");
            }

            // -------------------------------------------------------------------
            // 2. Add a new custom property (e.g., creator) under a custom namespace
            // -------------------------------------------------------------------
            const string customPrefix = "ex";
            const string customUri = "http://example.com/ns/";
            // Register the namespace if it hasn't been registered yet
            xmp.RegisterNamespaceURI(customPrefix, customUri);

            string customKey = $"{customPrefix}:creator";
            // Remove any existing entry with the same key to avoid duplicates
            if (xmp.Contains(customKey))
            {
                xmp.Remove(customKey);
            }
            // Add the new property – XmpValue can be constructed from a string
            xmp.Add(customKey, new XmpValue("John Doe"));

            // -------------------------------------------------------------------
            // 3. Save the updated PDF
            // -------------------------------------------------------------------
            xmp.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved as '{outputPath}'.");
    }
}
