// Remove and Enumerate XMP Metadata in a PDF
//
// Demonstrates how to bind XMP metadata to an existing PDF, delete specific XMP entries, parse the
// remaining metadata, and save the updated document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the XMP metadata facade to the existing PDF
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath); // or new MemoryStream(File.ReadAllBytes(inputPath))

        // Keys we want to remove (built‑in or custom). Use string identifiers.
        string[] keysToRemove = { "dc:creator", "dc:description", "xmp:CreateDate" };
        foreach (string key in keysToRemove)
        {
            if (xmp.Contains(key))
            {
                xmp.Remove(key);
                Console.WriteLine($"Removed XMP entry: {key}");
            }
        }

        // Enumerate the remaining XMP properties.
        // The facade does not expose a direct dictionary, so we obtain the raw packet
        // and parse the XML to a leaf‑node dictionary.
        byte[] rawPacket = xmp.GetXmpMetadata();
        var remaining = ParseXmpPacket(rawPacket);
        Console.WriteLine("Remaining XMP properties (leaf elements):");
        foreach (var kvp in remaining)
        {
            Console.WriteLine($"{kvp.Key} = {kvp.Value}");
        }

        // Save the updated PDF (the XMP packet is written back automatically).
        xmp.Save(outputPath);
        xmp.Close();

        Console.WriteLine($"PDF saved with updated XMP metadata to '{outputPath}'.");
    }

    // Helper: parse the XMP packet (XML) and return a dictionary of leaf element name → value.
    private static IDictionary<string, string> ParseXmpPacket(byte[] packet)
    {
        // Trim possible null‑bytes and BOM characters.
        string xml = Encoding.UTF8.GetString(packet)
            .Trim('\0', '\uFEFF', ' ', '\r', '\n');
        var dict = new Dictionary<string, string>();
        if (string.IsNullOrWhiteSpace(xml))
            return dict;
        try
        {
            XDocument doc = XDocument.Parse(xml);
            foreach (XElement e in doc.Descendants().Where(el => !el.HasElements))
            {
                // Use the full name (including namespace prefix) for clarity.
                string key = e.Name.LocalName;
                if (e.Name.Namespace != XNamespace.None)
                {
                    // Find the prefix that maps to this namespace in the document.
                    string prefix = e.GetPrefixOfNamespace(e.Name.Namespace);
                    if (!string.IsNullOrEmpty(prefix))
                        key = $"{prefix}:{key}";
                }
                dict[key] = e.Value;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to parse XMP packet: {ex.Message}");
        }
        return dict;
    }
}
