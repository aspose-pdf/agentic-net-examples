// Extract dc:creator from PDF XMP Metadata
//
// Demonstrates how to read the XMP packet from a PDF using Aspose.Pdf, parse the Dublin Core
// creator entries, and write them to a UTF‑8 text file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "CreatorXmp.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        using (Document doc = new Document(inputPdf))
        {
            // Retrieve the raw XMP packet via the core API
            byte[] xmpBytes;
            using (var ms = new MemoryStream())
            {
                doc.GetXmpMetadata(ms);
                xmpBytes = ms.ToArray();
            }

            if (xmpBytes == null || xmpBytes.Length == 0)
            {
                Console.WriteLine("No XMP metadata found in the document.");
                return;
            }

            // Convert the packet to a UTF‑8 string and parse it as XML
            string xmpString = Encoding.UTF8.GetString(xmpBytes);
            XDocument xmpDoc = XDocument.Parse(xmpString);

            // Namespaces used in XMP for Dublin Core and RDF
            XNamespace dc = "http://purl.org/dc/elements/1.1/";
            XNamespace rdf = "http://www.w3.org/1999/02/22-rdf-syntax-ns#";

            // Extract all <dc:creator><rdf:Seq><rdf:li>…</rdf:li></rdf:Seq></dc:creator> values
            var creatorValues = xmpDoc
                .Descendants(dc + "creator")
                .Descendants(rdf + "li")
                .Select(li => li.Value.Trim())
                .Where(v => !string.IsNullOrEmpty(v))
                .ToList();

            if (creatorValues.Count == 0)
            {
                Console.WriteLine("No dc:creator entries found in XMP metadata.");
                return;
            }

            // Write the creator values to the output text file (UTF‑8)
            File.WriteAllText(outputTxt, string.Join(Environment.NewLine, creatorValues), Encoding.UTF8);
            Console.WriteLine($"Creator(s) written to '{outputTxt}'.");
        }
    }
}
