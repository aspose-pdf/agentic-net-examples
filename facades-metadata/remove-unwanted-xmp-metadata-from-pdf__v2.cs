// Remove Unwanted XMP Metadata from a PDF
//
// The example opens a PDF, extracts its XMP packet, removes selected metadata entries, validates
// required fields, writes the modified XMP back, and saves the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Xml;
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Facade for XMP metadata manipulation
            PdfXmpMetadata xmpFacade = new PdfXmpMetadata();
            xmpFacade.BindPdf(doc);

            // Retrieve current XMP metadata as a byte[] packet
            byte[] xmpBytes = xmpFacade.GetXmpMetadata();
            // Convert the packet to a string for XML editing (UTF‑8 is the standard encoding for XMP)
            string xmpXml = Encoding.UTF8.GetString(xmpBytes);

            // Load the XML into an XmlDocument for editing
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmpXml);

            // ----- Remove unwanted XMP entries -----
            // Example: remove any <pdf:Producer> element
            XmlNode producerNode = xmlDoc.SelectSingleNode("//*[local-name()='Producer']");
            if (producerNode?.ParentNode != null)
                producerNode.ParentNode.RemoveChild(producerNode);

            // Add additional removal logic here as needed
            // e.g., remove custom namespaces, private tags, etc.

            // ----- Validate remaining metadata -----
            // Ensure required Dublin Core entries exist
            XmlNode titleNode   = xmlDoc.SelectSingleNode("//*[local-name()='title']");
            XmlNode creatorNode = xmlDoc.SelectSingleNode("//*[local-name()='creator']");

            if (titleNode == null)
                Console.WriteLine("Warning: XMP metadata missing dc:title.");
            if (creatorNode == null)
                Console.WriteLine("Warning: XMP metadata missing dc:creator.");

            // ----- Write the modified XML back to a string -----
            string modifiedXmp;
            using (StringWriter sw = new StringWriter())
            using (XmlTextWriter xw = new XmlTextWriter(sw))
            {
                xmlDoc.WriteTo(xw);
                xw.Flush();
                modifiedXmp = sw.ToString();
            }

            // Apply the updated XMP metadata to the document using the core API
            using (MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(modifiedXmp)))
            {
                doc.SetXmpMetadata(ms);
            }

            // Save the PDF; metadata changes are persisted
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated XMP metadata to '{outputPath}'.");
    }
}
