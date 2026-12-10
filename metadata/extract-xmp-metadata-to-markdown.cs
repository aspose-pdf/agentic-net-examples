// Extract XMP Metadata from PDF and Save as Markdown
//
// Loads a PDF file, retrieves its raw XMP metadata packet, and writes the XML content into a
// Markdown report file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string reportPath   = "XmpReport.md";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            string markdownContent;

            // Retrieve the raw XMP packet via the core API.
            using (MemoryStream ms = new MemoryStream())
            {
                doc.GetXmpMetadata(ms);
                string xmpXml = Encoding.UTF8.GetString(ms.ToArray()).Trim('\0', '\uFEFF', '\r', '\n', ' ');

                if (!string.IsNullOrWhiteSpace(xmpXml))
                {
                    // Build a simple Markdown report that includes the XML in a fenced code block.
                    markdownContent = "# XMP Metadata Summary\n\n" +
                                      "```xml\n" +
                                      xmpXml + "\n" +
                                      "```\n";
                }
                else
                {
                    markdownContent = "# XMP Metadata Summary\n\n" +
                                      "_No XMP metadata found in the document._\n";
                }
            }

            // Write the Markdown report to disk.
            File.WriteAllText(reportPath, markdownContent);
            Console.WriteLine($"XMP report saved to '{reportPath}'.");
        }
    }
}
