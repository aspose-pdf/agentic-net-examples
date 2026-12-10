// Export XMP Metadata to CSV
//
// The example loads a PDF with Aspose.Pdf, extracts its XMP metadata packet, parses the XML and
// writes each leaf element as a key/value pair into a CSV file.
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
        const string inputPdf = "input.pdf";
        const string csvPath   = "XmpExport.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Retrieve the raw XMP packet into a memory stream
            using (MemoryStream xmpStream = new MemoryStream())
            {
                doc.GetXmpMetadata(xmpStream);

                if (xmpStream.Length == 0)
                {
                    Console.WriteLine("No XMP metadata found in the document.");
                    return;
                }

                // Convert the stream to a UTF‑8 string and parse the XML
                string xmpXml = Encoding.UTF8.GetString(xmpStream.ToArray());
                XDocument xmpDoc = XDocument.Parse(xmpXml);

                // Prepare CSV writer
                using (StreamWriter writer = new StreamWriter(csvPath, false, Encoding.UTF8))
                {
                    // Write CSV header
                    writer.WriteLine("Key,Value");

                    // XMP stores data inside rdf:Description elements.
                    // Iterate over all leaf elements (elements without child elements) to get key/value pairs.
                    foreach (XElement leaf in xmpDoc.Descendants())
                    {
                        // Skip elements that have child elements (they are not simple key/value pairs)
                        if (leaf.HasElements) continue;

                        // The key is the local name (without namespace)
                        string key = leaf.Name.LocalName;
                        string value = leaf.Value?.Replace("\"", "\"\""); // Escape quotes for CSV

                        // Write CSV line, quoting the fields
                        writer.WriteLine($"\"{key}\",\"{value}\"");
                    }
                }

                Console.WriteLine($"XMP metadata exported to '{csvPath}'.");
            }
        }
    }
}
