// Extract XMP Metadata from PDF and Save as Text
//
// Demonstrates how to read the raw XMP packet from a PDF using Aspose.Pdf and write it to a
// plain‑text file. The example handles missing metadata gracefully.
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
        const string inputPath = "input.pdf";
        const string outputPath = "XmpSummary.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                string xmpXml;

                // Retrieve the raw XMP packet via the core API.
                using (MemoryStream ms = new MemoryStream())
                {
                    doc.GetXmpMetadata(ms);
                    if (ms.Length > 0)
                    {
                        // Convert the UTF‑8 byte array to a string.
                        xmpXml = Encoding.UTF8.GetString(ms.ToArray());
                    }
                    else
                    {
                        // No XMP metadata present.
                        xmpXml = string.Empty;
                    }
                }

                // Save the XML (or empty string) to a plain‑text file.
                File.WriteAllText(outputPath, xmpXml);
            }

            Console.WriteLine($"XMP summary saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
