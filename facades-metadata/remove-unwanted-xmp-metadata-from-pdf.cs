// Remove Unwanted XMP Metadata from PDF
//
// Loads a PDF, binds its XMP packet, removes specified XMP properties, enumerates the remaining
// metadata, and saves the updated PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.Collections.Generic;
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        // ------------------------------------------------------------
        // Ensure an input PDF exists – create a minimal one if needed.
        // ------------------------------------------------------------
        if (!File.Exists(inputPath))
        {
            using var placeholder = new Document();
            placeholder.Pages.Add();
            placeholder.Save(inputPath);
        }

        // ------------------------------------------------------------
        // Load the PDF into a PdfXmpMetadata instance using a stream.
        // ------------------------------------------------------------
        byte[] pdfBytes = File.ReadAllBytes(inputPath);
        using var pdfStream = new MemoryStream(pdfBytes);
        pdfStream.Position = 0; // make sure we are at the beginning
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(pdfStream); // bind the PDF's XMP packet

        // ------------------------------------------------------------
        // Define the XMP properties we want to remove.
        // ------------------------------------------------------------
        var unwantedProperties = new List<string>
        {
            "dc:creator",
            "xmp:ModifyDate"
        };

        // ------------------------------------------------------------
        // Remove each unwanted property if it exists.
        // ------------------------------------------------------------
        foreach (string propName in unwantedProperties)
        {
            if (xmp.Contains(propName))
            {
                xmp.Remove(propName);
                Console.WriteLine($"Removed XMP property: {propName}");
            }
        }

        // ------------------------------------------------------------
        // Enumerate the remaining XMP properties.
        // ------------------------------------------------------------
        byte[] rawPacket = xmp.GetXmpMetadata();
        var remaining = new Dictionary<string, string>();
        if (rawPacket != null && rawPacket.Length > 0)
        {
            string xmlString = Encoding.UTF8.GetString(rawPacket)
                .Trim('\0', '\uFEFF', ' ', '\r', '\n');
            if (!string.IsNullOrWhiteSpace(xmlString))
            {
                XDocument doc = XDocument.Parse(xmlString);
                foreach (XElement leaf in doc.Descendants().Where(e => !e.HasElements))
                {
                    // Use the full name (including namespace prefix) as the key
                    string key = leaf.Name.LocalName;
                    XNamespace ns = leaf.Name.Namespace;
                    if (!ns.Equals(XNamespace.None) && doc.Root != null)
                    {
                        string prefix = doc.Root.GetPrefixOfNamespace(ns);
                        if (!string.IsNullOrEmpty(prefix))
                            key = $"{prefix}:{leaf.Name.LocalName}";
                    }
                    remaining[key] = leaf.Value;
                }
            }
        }

        Console.WriteLine("Remaining XMP properties:");
        foreach (var kvp in remaining)
        {
            Console.WriteLine($"{kvp.Key} = {kvp.Value}");
        }

        // ------------------------------------------------------------
        // Save the PDF with the updated XMP metadata.
        // ------------------------------------------------------------
        xmp.Save(outputPath);
        xmp.Close();
        Console.WriteLine($"PDF saved with updated XMP metadata to '{outputPath}'.");
    }
}
