// Add and Enumerate XMP Metadata in a PDF
//
// Demonstrates how to bind a PDF to the PdfXmpMetadata facade, register namespaces, add or replace
// XMP properties, save the PDF, and then read back and list all leaf metadata elements.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for output PDF (input will be generated on‑the‑fly)
        const string outputPath = "output_with_xmp.pdf";

        // ------------------------------------------------------------
        // 0. Create a minimal PDF in memory – this replaces the missing "input.pdf"
        // ------------------------------------------------------------
        byte[] pdfBytes;
        using (var doc = new Document())
        {
            doc.Pages.Add(); // at least one page is required for XMP binding
            using (var ms = new MemoryStream())
            {
                doc.Save(ms);
                pdfBytes = ms.ToArray();
            }
        }

        // ------------------------------------------------------------
        // 1. Bind the PDF bytes to a PdfXmpMetadata facade
        // ------------------------------------------------------------
        var xmp = new PdfXmpMetadata();
        // Keep the stream alive until after we have saved the PDF
        var pdfStream = new MemoryStream(pdfBytes);
        pdfStream.Position = 0; // ensure the stream is at the beginning
        xmp.BindPdf(pdfStream);

        // ------------------------------------------------------------
        // 2. Register the namespaces that will be used for custom keys
        // ------------------------------------------------------------
        xmp.RegisterNamespaceURI("dc",   "http://purl.org/dc/elements/1.1/");
        xmp.RegisterNamespaceURI("pdf",  "http://ns.adobe.com/pdf/1.3/");
        xmp.RegisterNamespaceURI("xmp",  "http://ns.adobe.com/xap/1.0/");

        // ------------------------------------------------------------
        // 3. Add (or replace) the desired XMP properties
        // ------------------------------------------------------------
        void AddOrReplace(string key, XmpValue value)
        {
            if (xmp.Contains(key))
            {
                xmp.Remove(key);
            }
            xmp.Add(key, value);
        }

        AddOrReplace("dc:title",       new XmpValue("Sample PDF"));
        AddOrReplace("dc:creator",     new XmpValue("John Doe"));
        AddOrReplace("dc:description", new XmpValue("Demo document for XMP metadata"));
        AddOrReplace("pdf:Producer",   new XmpValue("Aspose.Pdf for .NET"));
        AddOrReplace("xmp:CreateDate", new XmpValue(DateTime.UtcNow));

        // ------------------------------------------------------------
        // 4. Save the PDF with the updated XMP packet
        // ------------------------------------------------------------
        xmp.Save(outputPath);
        // Close the facade and the stream after saving
        xmp.Close();
        pdfStream.Dispose();
        Console.WriteLine($"PDF saved with updated XMP metadata to '{outputPath}'.");

        // ------------------------------------------------------------
        // 5. Read back the XMP packet and enumerate all leaf elements
        // ------------------------------------------------------------
        var reader = new PdfXmpMetadata();
        reader.BindPdf(outputPath);
        byte[] rawPacket = reader.GetXmpMetadata();
        reader.Close();

        // Trim possible leading/trailing nulls or BOM before parsing
        string xmlString = Encoding.UTF8.GetString(rawPacket)
                                            .Trim('\0', '\uFEFF', ' ', '\r', '\n');
        var dict = new Dictionary<string, string>();
        if (!string.IsNullOrWhiteSpace(xmlString))
        {
            XDocument xml = XDocument.Parse(xmlString);
            foreach (XElement leaf in xml.Descendants())
            {
                if (!leaf.HasElements)
                {
                    dict[leaf.Name.LocalName] = leaf.Value;
                }
            }
        }

        Console.WriteLine("Current XMP metadata properties (leaf elements):");
        foreach (var kvp in dict)
        {
            Console.WriteLine($"{kvp.Key} = {kvp.Value}");
        }
    }
}
