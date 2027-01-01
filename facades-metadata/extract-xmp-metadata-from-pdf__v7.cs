// Extract and Export PDF XMP Metadata
//
// Demonstrates how to load a PDF with Aspose.Pdf, retrieve its XMP metadata, enumerate the XML
// fields, and save both a readable text file and the raw XMP packet.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string metadataTxtPath = "metadata.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document – PdfXmpMetadata works with a Document instance, not a file path.
        using (Document doc = new Document(pdfPath))
        {
            // Instantiate PdfXmpMetadata with the Document object.
            using (PdfXmpMetadata xmp = new PdfXmpMetadata(doc))
            {
                // GetXmpMetadata returns a byte[]; convert it to a UTF‑8 string for XML parsing.
                byte[] xmpBytes = xmp.GetXmpMetadata();

                if (xmpBytes == null || xmpBytes.Length == 0)
                {
                    Console.WriteLine("No XMP metadata present in the PDF.");
                    return;
                }

                string xmpXml = Encoding.UTF8.GetString(xmpBytes);

                // Parse the XML and enumerate all elements.
                XDocument xmlDoc = XDocument.Parse(xmpXml);

                using (StreamWriter writer = new StreamWriter(metadataTxtPath, false))
                {
                    foreach (XElement element in xmlDoc.Descendants())
                    {
                        string name = element.Name.LocalName;
                        if (!string.IsNullOrEmpty(element.Name.NamespaceName))
                        {
                            string prefix = element.GetPrefixOfNamespace(element.Name.Namespace);
                            if (!string.IsNullOrEmpty(prefix))
                                name = $"{prefix}:{name}";
                        }

                        string value = element.Value;
                        writer.WriteLine($"{name}: {value}");
                    }
                }

                // Save the raw XMP XML. The SaveXmpMetadata method may be unavailable in some versions,
                // so we write the byte array directly.
                string rawXmpPath = Path.ChangeExtension(pdfPath, ".xmp");
                File.WriteAllBytes(rawXmpPath, xmpBytes);

                Console.WriteLine($"Metadata exported to '{metadataTxtPath}'.");
                Console.WriteLine($"Raw XMP saved to '{rawXmpPath}'.");
            }
        }
    }
}
