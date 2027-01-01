// Add Custom XMP Metadata to PDF and Export to Text
//
// Demonstrates how to bind a PDF to the XMP metadata facade, add a custom metadata entry
// (ProjectPhase), save the updated PDF, and extract all metadata into a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string metaFile = "ProjectPhaseMeta.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Bind the PDF to the XMP metadata facade.
        // ------------------------------------------------------------
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);

        // ------------------------------------------------------------
        // 2. Register a custom namespace (optional but recommended).
        // ------------------------------------------------------------
        const string prefix = "ex";
        const string uri = "http://example.com/ns/";
        xmp.RegisterNamespaceURI(prefix, uri);

        // ------------------------------------------------------------
        // 3. Add or update the custom metadata entry "ProjectPhase".
        //    The key must be qualified with the namespace prefix.
        // ------------------------------------------------------------
        string qualifiedKey = $"{prefix}:ProjectPhase";
        if (xmp.Contains(qualifiedKey))
        {
            // Overwrite existing value – remove first to avoid duplicate entries.
            xmp.Remove(qualifiedKey);
        }
        // PdfXmpMetadata.Add accepts a string value directly; no need for XmpValue.
        xmp.Add(qualifiedKey, "Design");

        // ------------------------------------------------------------
        // 4. Save the PDF with the updated XMP packet.
        // ------------------------------------------------------------
        xmp.Save(outputPath);
        xmp.Close();

        // ------------------------------------------------------------
        // 5. Retrieve the raw XMP packet and parse it into a dictionary.
        // ------------------------------------------------------------
        var reader = new PdfXmpMetadata();
        reader.BindPdf(outputPath);
        byte[] rawPacket = reader.GetXmpMetadata();
        reader.Close();

        // The packet may contain leading/trailing nulls – trim them before parsing.
        string xmlString = Encoding.UTF8.GetString(rawPacket)
            .Trim('\0', '\uFEFF', ' ', '\r', '\n');

        var dict = new Dictionary<string, string>();
        try
        {
            XDocument xml = XDocument.Parse(xmlString);
            // Walk through all leaf elements (elements without child elements).
            foreach (XElement leaf in xml.Descendants().Where(e => !e.HasElements))
            {
                // Use the full name (including namespace prefix) as the key.
                string key = leaf.Name.LocalName;
                if (!string.IsNullOrEmpty(leaf.Name.NamespaceName))
                {
                    // Retrieve the prefix that maps to this namespace.
                    string nsPrefix = leaf.GetPrefixOfNamespace(leaf.Name.Namespace);
                    if (!string.IsNullOrEmpty(nsPrefix))
                        key = $"{nsPrefix}:{leaf.Name.LocalName}";
                }
                dict[key] = leaf.Value;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to parse XMP metadata: {ex.Message}");
        }

        // ------------------------------------------------------------
        // 6. Write the custom metadata dictionary to a text file.
        // ------------------------------------------------------------
        using (var writer = new StreamWriter(metaFile, false, Encoding.UTF8))
        {
            foreach (var kvp in dict)
            {
                writer.WriteLine($"{kvp.Key} = {kvp.Value}");
            }
        }

        Console.WriteLine($"Metadata updated and saved to '{outputPath}'.");
        Console.WriteLine($"Custom metadata written to '{metaFile}'.");
    }
}
