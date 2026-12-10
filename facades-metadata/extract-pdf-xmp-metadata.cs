// Extract and Save PDF XMP Metadata
//
// The example loads a PDF, binds the XMP metadata facade, extracts the raw XMP packet, parses it
// into individual properties, and writes those properties to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string metadataFile = "metadata.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        // Bind the XMP metadata facade to the PDF file
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPdf);

        // Retrieve the raw XMP packet (as a byte array)
        byte[] packet = xmp.GetXmpMetadata();
        xmp.Close();

        // Parse the packet as XML and flatten it into a dictionary of leaf elements
        var properties = new Dictionary<string, string>();
        if (packet != null && packet.Length > 0)
        {
            string xmlString = Encoding.UTF8.GetString(packet)
                .Trim('\0', '\uFEFF', ' ', '\r', '\n');
            if (!string.IsNullOrWhiteSpace(xmlString))
            {
                XDocument xml = XDocument.Parse(xmlString);
                foreach (XElement element in xml.Descendants())
                {
                    if (!element.HasElements)
                    {
                        // Use the full element name (including namespace prefix if present)
                        string key = element.Name.LocalName;
                        if (!string.IsNullOrEmpty(element.Name.NamespaceName))
                        {
                            // Preserve prefix by looking it up from the document's namespaces
                            XNamespace ns = element.Name.Namespace;
                            string prefix = xml.Root.GetPrefixOfNamespace(ns);
                            if (!string.IsNullOrEmpty(prefix))
                                key = $"{prefix}:{key}";
                        }
                        properties[key] = element.Value;
                    }
                }
            }
        }

        // Write each property to the metadata file
        using (var writer = new StreamWriter(metadataFile, false))
        {
            foreach (var kvp in properties)
            {
                writer.WriteLine($"{kvp.Key}: {kvp.Value}");
            }
        }

        Console.WriteLine($"XMP metadata enumerated and saved to '{metadataFile}'.");
    }
}
