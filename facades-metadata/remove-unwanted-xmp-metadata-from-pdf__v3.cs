// Remove Unwanted XMP Metadata from PDF
//
// Shows how to bind a PDF with PdfXmpMetadata, delete specific XMP entries, validate the resulting
// XML packet, and save the cleaned PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Instantiate the XMP metadata facade and bind the PDF
            using (var xmp = new PdfXmpMetadata())
            {
                xmp.BindPdf(inputPdf);

                // Unwanted XMP entries defined as (namespace URI, property name)
                var unwantedEntries = new (string ns, string name)[]
                {
                    ("http://purl.org/dc/elements/1.1/", "creator"),
                    ("http://ns.adobe.com/xap/1.0/", "CreateDate"),
                    ("http://ns.adobe.com/pdf/1.3/", "Producer")
                };

                // Remove each unwanted entry by scanning the existing keys
                foreach (var (ns, name) in unwantedEntries)
                {
                    // Find keys that match the namespace URI and property name
                    var matchingKeys = xmp.Keys
                        .Where(k =>
                        {
                            var parts = k.Split(':');
                            if (parts.Length != 2) return false;
                            var prefix = parts[0];
                            var localName = parts[1];
                            var uri = xmp.GetNamespaceURIByPrefix(prefix);
                            return string.Equals(uri, ns, StringComparison.Ordinal) &&
                                   string.Equals(localName, name, StringComparison.Ordinal);
                        })
                        .ToList();

                    // Remove each matching key
                    foreach (var key in matchingKeys)
                    {
                        if (xmp.Contains(key))
                        {
                            xmp.Remove(key);
                            Console.WriteLine($"Removed XMP entry: {key}");
                        }
                    }
                }

                // Simple validation: ensure the resulting XMP packet is well‑formed XML.
                // Aspose.Pdf does not expose a direct schema‑validation API.
                bool isValid = true;
                try
                {
                    byte[] rawPacket = xmp.GetXmpMetadata();
                    // Trim possible null‑terminators and BOM before parsing
                    string xmlString = System.Text.Encoding.UTF8.GetString(rawPacket)
                        .Trim('\0', '\uFEFF', ' ', '\r', '\n');
                    XDocument.Parse(xmlString);
                }
                catch (Exception ex)
                {
                    isValid = false;
                    Console.WriteLine($"XMP validation error: {ex.Message}");
                }

                if (!isValid)
                {
                    Console.WriteLine("Warning: XMP metadata is not well‑formed XML.");
                }

                // Save the modified PDF
                xmp.Save(outputPdf);
                Console.WriteLine($"PDF saved with cleaned XMP metadata to '{outputPdf}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}
