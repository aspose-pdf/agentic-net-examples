// Embed XMP Metadata into a PDF and Generate a Summary Report
//
// Demonstrates how to bind a PDF with the PdfXmpMetadata facade, add Dublin Core XMP properties,
// save the updated document, retrieve the raw XMP packet, and write a simple summary report.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";
        const string outputPdf  = "output_with_xmp.pdf";
        const string reportPath = "xmp_report.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // ---------------------------------------------------------------------
        // 1. Bind the PDF and embed XMP metadata using PdfXmpMetadata facade.
        // ---------------------------------------------------------------------
        using (var xmp = new PdfXmpMetadata())
        {
            // Bind to the source PDF (file path or stream is accepted).
            xmp.BindPdf(inputPdf);

            // Register the Dublin Core namespace used in the sample XML.
            xmp.RegisterNamespaceURI("dc", "http://purl.org/dc/elements/1.1/");

            // Add (or replace) the desired XMP properties.
            // The API works with XmpValue objects; simple strings are wrapped automatically.
            // If a property already exists, remove it first to avoid duplicates.
            void Set(string key, XmpValue value)
            {
                if (xmp.Contains(key))
                    xmp.Remove(key);
                xmp.Add(key, value);
            }

            Set("dc:title",      new XmpValue("Sample PDF Title"));
            Set("dc:creator",    new XmpValue("John Doe"));
            Set("dc:description",new XmpValue("Sample description for PDF."));

            // Save the PDF with the new XMP packet.
            xmp.Save(outputPdf);
            // Close the facade (releases the bound document).
            xmp.Close();
        }

        // ---------------------------------------------------------------------
        // 2. Retrieve the raw XMP packet, parse it and write a summary report.
        // ---------------------------------------------------------------------
        byte[] rawPacket;
        using (var reader = new PdfXmpMetadata())
        {
            reader.BindPdf(outputPdf);
            rawPacket = reader.GetXmpMetadata(); // returns byte[]
            reader.Close();
        }

        // Convert the byte[] to a UTF‑8 string, trimming possible BOM/NULL chars.
        string rawXml = Encoding.UTF8.GetString(rawPacket)
                                         .Trim('\0', '\uFEFF', '\r', '\n', ' ');

        // Parse the XML.
        XDocument xmlDoc = XDocument.Parse(rawXml);

        // Write a simple leaf‑node summary.
        using (StreamWriter writer = new StreamWriter(reportPath))
        {
            writer.WriteLine("XMP Metadata Summary");
            writer.WriteLine("====================");
            foreach (XElement element in xmlDoc.Descendants())
            {
                if (!element.HasElements && !string.IsNullOrWhiteSpace(element.Value))
                {
                    writer.WriteLine($"{element.Name.LocalName}: {element.Value}");
                }
            }
        }

        Console.WriteLine($"XMP metadata embedded and saved to '{outputPdf}'.");
        Console.WriteLine($"Summary report written to '{reportPath}'.");
    }
}
