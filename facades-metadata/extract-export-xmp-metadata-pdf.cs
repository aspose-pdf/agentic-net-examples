// Extract and Export PDF XMP Metadata
//
// Demonstrates how to bind a PDF to the XMP metadata handler, retrieve the XMP packet, enumerate
// its elements, and save the raw metadata to an external XML file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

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

        // Bind the PDF file to the XMP metadata handler
        using (var xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPdf);

            // Retrieve the XMP metadata as a byte array and convert to a UTF‑8 string
            byte[] xmpBytes = xmp.GetXmpMetadata();
            string xmpXml = Encoding.UTF8.GetString(xmpBytes);

            // Load the XML into an XmlDocument for enumeration
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmpXml);

            Console.WriteLine("XMP Metadata Elements:");
            foreach (XmlNode node in xmlDoc.DocumentElement.ChildNodes)
            {
                // Print each element name and its inner text
                Console.WriteLine($"{node.Name}: {node.InnerText}");
            }

            // Export the raw XMP packet to an external file
            File.WriteAllBytes(outputMetadata, xmpBytes);
            Console.WriteLine($"Metadata exported to '{outputMetadata}'.");
        }
    }
}
