// Add XMP Metadata to PDF and List Its Properties
//
// Demonstrates how to bind a PDF to Aspose.Pdf.Facades.PdfXmpMetadata, set built‑in and custom XMP
// properties, enumerate them by parsing the raw XMP packet, and save the updated PDF.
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
        const string outputPath = "output_xmp.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the XMP metadata handler
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);

        // Helper to (re)write built‑in XMP properties safely
        void SetBuiltin(DefaultMetadataProperties prop, XmpValue value)
        {
            if (xmp.Contains(prop))
                xmp.Remove(prop);
            xmp.Add(prop, value);
        }

        // Write some built‑in properties
        SetBuiltin(DefaultMetadataProperties.CreatorTool, new XmpValue("Aspose.Pdf for .NET"));
        SetBuiltin(DefaultMetadataProperties.MetadataDate, new XmpValue(DateTime.UtcNow));
        SetBuiltin(DefaultMetadataProperties.CreateDate, new XmpValue(DateTime.UtcNow));

        // Register a custom namespace and add custom properties
        xmp.RegisterNamespaceURI("dc", "http://purl.org/dc/elements/1.1/");
        xmp.Add("dc:title", new XmpValue("Sample Document Title"));
        xmp.Add("dc:creator", new XmpValue("John Doe"));
        xmp.Add("dc:description", new XmpValue("This PDF contains sample XMP metadata."));

        // Enumerate all XMP properties – the API does not expose GetAllProperties,
        // so we retrieve the raw XMP packet and parse it as XML.
        byte[] rawPacket = xmp.GetXmpMetadata();
        var properties = new Dictionary<string, string>();
        if (rawPacket != null && rawPacket.Length > 0)
        {
            // Convert to string, trimming possible null‑terminators and BOM.
            string xmlString = Encoding.UTF8.GetString(rawPacket)
                .Trim('\0', '\uFEFF', ' ', '\r', '\n');
            try
            {
                XDocument doc = XDocument.Parse(xmlString);
                // Walk through all leaf elements (elements without child elements).
                foreach (XElement leaf in doc.Descendants().Where(e => !e.HasElements))
                {
                    // Use the full name (including namespace prefix) as the key.
                    string key = leaf.Name.LocalName;
                    if (!string.IsNullOrEmpty(leaf.Name.NamespaceName))
                    {
                        // Find the prefix for the namespace.
                        // GetPrefixOfNamespace returns the prefix string for a given XNamespace.
                        string prefix = doc.Root.GetPrefixOfNamespace(leaf.Name.Namespace) ?? "";
                        if (!string.IsNullOrEmpty(prefix))
                            key = $"{prefix}:{leaf.Name.LocalName}";
                    }
                    properties[key] = leaf.Value;
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to parse XMP XML: {ex.Message}");
            }
        }

        Console.WriteLine("XMP metadata properties:");
        foreach (var kvp in properties)
        {
            Console.WriteLine($"{kvp.Key} = {kvp.Value}");
        }

        // Save the PDF with the updated XMP metadata
        xmp.Save(outputPath);
        xmp.Close();
        Console.WriteLine($"PDF saved with XMP metadata to '{outputPath}'.");
    }
}
