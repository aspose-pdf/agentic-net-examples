// Convert PDF to PDF 2.0 and Extract XMP Metadata
//
// Demonstrates converting a PDF with deprecated Info fields to PDF 2.0 while preserving metadata,
// and extracting the XMP metadata to an XML file.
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
        const string outputPdf = "output.pdf";
        const string xmpPath = "TransferVerification.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Convert the document to PDF 2.0 while preserving existing Info fields
                doc.Convert("conversion_log.xml", PdfFormat.v_2_0, ConvertErrorAction.Delete);
                doc.Save(outputPdf);

                // Extract XMP metadata (if present) and write it to an XML file
                using (MemoryStream ms = new MemoryStream())
                {
                    doc.GetXmpMetadata(ms);
                    if (ms.Length > 0)
                    {
                        string xmp = Encoding.UTF8.GetString(ms.ToArray());
                        File.WriteAllText(xmpPath, xmp);
                    }
                    else
                    {
                        Console.WriteLine("No XMP metadata found in the document.");
                    }
                }
            }

            Console.WriteLine($"PDF saved as PDF 2.0 to '{outputPdf}'.");
            Console.WriteLine($"XMP metadata extracted to '{xmpPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
