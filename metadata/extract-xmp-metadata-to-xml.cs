// Extract XMP Metadata from PDF to XML
//
// Demonstrates how to read the raw XMP packet from a PDF document using Aspose.Pdf and save it as
// an XML file. The example handles cases where no XMP metadata is present.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "XmpData.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Extract the raw XMP packet. If the PDF does not contain XMP metadata,
            // the stream will be empty.
            using (MemoryStream ms = new MemoryStream())
            {
                doc.GetXmpMetadata(ms);
                if (ms.Length == 0)
                {
                    Console.WriteLine("No XMP metadata found in the document.");
                    return;
                }

                // The packet is already an XML representation; write it directly to a file.
                File.WriteAllBytes(outputPath, ms.ToArray());
            }
        }

        Console.WriteLine($"XMP packet saved to '{outputPath}'.");
    }
}
