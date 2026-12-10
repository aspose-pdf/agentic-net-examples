// Extract and Export XMP Metadata from a PDF
//
// Loads a PDF, reads its XMP metadata using Aspose.Pdf.Facades.PdfXmpMetadata, enumerates the XML
// nodes, and saves the metadata to an external XML file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Xml;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputMetadata = "metadata.xml";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Bind the PDF to the XMP metadata handler
        using (var xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPdf);

            // Retrieve XMP metadata as a byte array and convert to string
            byte[] xmpBytes = xmp.GetXmpMetadata();
            string xmpXml = Encoding.UTF8.GetString(xmpBytes);

            if (string.IsNullOrWhiteSpace(xmpXml))
            {
                Console.WriteLine("No XMP metadata found in the PDF.");
            }
            else
            {
                // Parse the XML and enumerate its elements
                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(xmpXml);
                Console.WriteLine("XMP Metadata Elements:");
                if (xmlDoc.DocumentElement != null)
                    EnumerateXmlNode(xmlDoc.DocumentElement, 0);
            }

            // Export the XMP metadata to an external file
            xmp.Save(outputMetadata);
            Console.WriteLine($"XMP metadata exported to '{outputMetadata}'.");
        }
    }

    static void EnumerateXmlNode(XmlNode node, int depth)
    {
        if (node == null) return;
        string indent = new string(' ', depth * 2);
        Console.WriteLine($"{indent}<{{node.Name}}>: {{node.InnerText.Trim()}}");
        foreach (XmlNode child in node.ChildNodes)
        {
            EnumerateXmlNode(child, depth + 1);
        }
    }
}
