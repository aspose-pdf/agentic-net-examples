// Create Full Metadata XML Report for PDF
//
// The example loads a PDF, extracts both standard document information and embedded XMP metadata,
// and combines them into a single XML file named FullMetadataReport.xml.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Xml.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input PDF path
        const string inputPdfPath = "input.pdf";
        // Output XML report path
        const string outputXmlPath = "FullMetadataReport.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // ----- Extract standard PDF Info metadata -----
            var info = doc.Info;
            XElement infoElement = new XElement("Info",
                new XElement("Title",       info.Title ?? string.Empty),
                new XElement("Author",      info.Author ?? string.Empty),
                new XElement("Subject",     info.Subject ?? string.Empty),
                new XElement("Keywords",    info.Keywords ?? string.Empty),
                new XElement("Creator",     info.Creator ?? string.Empty),
                new XElement("Producer",    info.Producer ?? string.Empty),
                new XElement("CreationDate", info.CreationDate != DateTime.MinValue ? info.CreationDate.ToString("o") : string.Empty),
                new XElement("ModDate",      info.ModDate != DateTime.MinValue ? info.ModDate.ToString("o") : string.Empty)
            );

            // ----- Extract XMP metadata (if present) -----
            // Use Document.GetXmpMetadata to obtain the raw XMP packet.
            string xmpXml = string.Empty;
            using (MemoryStream xmpStream = new MemoryStream())
            {
                // GetXmpMetadata writes the packet to the provided stream; if the document has no XMP the stream will stay empty.
                doc.GetXmpMetadata(xmpStream);
                if (xmpStream.Length > 0)
                {
                    xmpXml = Encoding.UTF8.GetString(xmpStream.ToArray());
                }
            }

            // Wrap the raw XMP XML in a CDATA section to preserve its structure
            XElement xmpElement = new XElement("XMP",
                new XCData(xmpXml)
            );

            // ----- Build the combined XML report -----
            XDocument report = new XDocument(
                new XElement("FullMetadataReport",
                    infoElement,
                    xmpElement
                )
            );

            // Save the XML report to the specified file
            report.Save(outputXmlPath);
        }

        Console.WriteLine($"Metadata report saved to '{outputXmlPath}'.");
    }
}
