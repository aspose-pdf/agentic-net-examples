// Extract XMP Metadata from PDF and Generate Report
//
// Demonstrates how to bind a PDF to PdfXmpMetadata, retrieve the XMP packet, parse the XML, and
// write a human‑readable metadata report file.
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
        const string reportPath = "metadata_report.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Bind the PDF file to the XMP metadata facade
            using (PdfXmpMetadata xmp = new PdfXmpMetadata())
            {
                // BindPdf accepts a file path, a Stream or a MemoryStream (no byte[] overload)
                xmp.BindPdf(inputPdf);

                // Get the raw XMP packet as a byte array (the correct API in Aspose.Pdf)
                byte[] packet = xmp.GetXmpMetadata();
                string xmpXml = packet != null && packet.Length > 0
                    ? Encoding.UTF8.GetString(packet)
                    : string.Empty;

                // Create a human‑readable report
                using (StreamWriter writer = new StreamWriter(reportPath))
                {
                    writer.WriteLine($"XMP Metadata Report for '{Path.GetFileName(inputPdf)}'");
                    writer.WriteLine(new string('=', 50));

                    if (string.IsNullOrWhiteSpace(xmpXml))
                    {
                        writer.WriteLine("No XMP metadata found.");
                    }
                    else
                    {
                        XmlDocument doc = new XmlDocument();
                        doc.LoadXml(xmpXml);
                        WriteElement(doc.DocumentElement, writer, 0);
                    }
                }
            }

            Console.WriteLine($"Metadata report saved to '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // Recursively writes XML elements and their attributes/values to the report
    static void WriteElement(XmlNode node, StreamWriter writer, int indent)
    {
        if (node == null) return; // defensive null‑check to silence warnings

        string indentStr = new string(' ', indent * 2);

        if (node.NodeType == XmlNodeType.Element)
        {
            writer.Write($"{indentStr}{node.Name}");

            // Write any attributes of the element
            if (node.Attributes != null && node.Attributes.Count > 0)
            {
                foreach (XmlAttribute attr in node.Attributes)
                {
                    writer.Write($" [{attr.Name}=\"{attr.Value}\"]");
                }
            }
            writer.WriteLine();

            // If the element contains only text, write the value
            if (!string.IsNullOrWhiteSpace(node.InnerText) &&
                node.ChildNodes.Count == 1 &&
                node.FirstChild.NodeType == XmlNodeType.Text)
            {
                writer.WriteLine($"{indentStr}  Value: {node.InnerText.Trim()}");
            }

            // Recurse into child elements
            foreach (XmlNode child in node.ChildNodes)
            {
                WriteElement(child, writer, indent + 1);
            }
        }
    }
}
