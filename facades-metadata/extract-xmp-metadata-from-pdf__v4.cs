// Extract PDF XMP Metadata to Text File
//
// Shows how to bind a PDF with PdfXmpMetadata, retrieve the XMP packet, parse selected XMP fields,
// and write them to a plain‑text metadata file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string metadataPath = "metadata.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Bind the PDF to a PdfXmpMetadata facade
            using (var xmp = new PdfXmpMetadata())
            {
                xmp.BindPdf(pdfPath);

                // Retrieve the raw XMP packet and parse it as XML
                byte[] packet = xmp.GetXmpMetadata();
                // The packet may contain leading/trailing nulls or BOM – trim them
                string xml = Encoding.UTF8.GetString(packet)
                                 .Trim('\0', '\uFEFF', ' ', '\r', '\n');
                var doc = XDocument.Parse(xml);

                // Helper to read a value by its qualified name (e.g., "dc:title")
                string GetValue(string qualifiedName)
                {
                    // Split prefix and local name
                    var parts = qualifiedName.Split(':');
                    if (parts.Length != 2) return string.Empty;
                    string localName = parts[1];

                    // Find the first element with the matching local name (ignoring namespace)
                    var element = doc.Descendants()
                                     .FirstOrDefault(e => e.Name.LocalName.Equals(localName, StringComparison.OrdinalIgnoreCase));
                    if (element == null) return string.Empty;

                    // If the element contains child elements (e.g., an rdf:Alt for title), concatenate their values
                    if (element.HasElements)
                    {
                        // Join all leaf values with a comma
                        var leafValues = element.Descendants()
                                                .Where(le => !le.HasElements)
                                                .Select(le => le.Value.Trim())
                                                .Where(v => !string.IsNullOrEmpty(v));
                        return string.Join(", ", leafValues);
                    }
                    return element.Value.Trim();
                }

                // Retrieve selected XMP properties
                string title      = GetValue("dc:title");
                string creator    = GetValue("dc:creator");
                string producer   = GetValue("pdf:Producer");
                string createDate = GetValue("xmp:CreateDate");

                // Write the extracted metadata to a plain‑text file
                using (var writer = new StreamWriter(metadataPath, false))
                {
                    writer.WriteLine($"Title: {title}");
                    writer.WriteLine($"Creator: {creator}");
                    writer.WriteLine($"Producer: {producer}");
                    writer.WriteLine($"CreateDate: {createDate}");
                }

                Console.WriteLine($"Metadata extracted to '{metadataPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
