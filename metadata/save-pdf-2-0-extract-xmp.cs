// Save PDF as PDF 2.0 with Info fields and extract XMP metadata
//
// Demonstrates how to set standard document information, convert a PDF to PDF 2.0, save it, and
// extract the XMP metadata to an XML file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_pdf20.pdf";
        const string xmpPath    = "XmpTransferCheck.xml";
        const string logPath    = "conversion_log.xml"; // temporary log for Convert()

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set standard document information fields
            doc.Info.Title    = "Sample PDF Title";
            doc.Info.Author   = "John Doe";
            doc.Info.Subject  = "Demo PDF 2.0";
            doc.Info.Keywords = "Aspose.Pdf, PDF 2.0, XMP";

            // Change the PDF version to 2.0 using Document.Convert (Version property is read‑only)
            doc.Convert(logPath, PdfFormat.v_2_0, ConvertErrorAction.Delete);

            // Save as PDF 2.0
            doc.Save(outputPath);

            // Extract XMP metadata to an XML file using the core GetXmpMetadata API
            using (MemoryStream ms = new MemoryStream())
            {
                doc.GetXmpMetadata(ms);
                if (ms.Length > 0)
                {
                    File.WriteAllBytes(xmpPath, ms.ToArray());
                }
                else
                {
                    // Create an empty placeholder if no XMP metadata exists
                    File.WriteAllText(xmpPath, "<xmpmeta></xmpmeta>");
                    Console.WriteLine("No XMP metadata found; created empty placeholder.");
                }
            }
        }

        Console.WriteLine($"PDF saved as PDF 2.0 to '{outputPath}'. XMP extracted to '{xmpPath}'.");
    }
}
