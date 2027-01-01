// Add Custom Metadata and Generate PDF Metadata Report
//
// Demonstrates how to add a custom metadata entry to a PDF using PdfFileInfo and then enumerate all
// metadata (built‑in and custom) with PdfXmpMetadata to create a text report.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // PdfFileInfo and PdfXmpMetadata live here

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string reportPath = "DepartmentMetaReport.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // -------------------------------------------------------------------
            // 1. Add custom metadata using PdfFileInfo (the facade that supports SetMetaInfo).
            // -------------------------------------------------------------------
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf))
            {
                pdfInfo.SetMetaInfo("Department", "HR");
            }

            // -------------------------------------------------------------------
            // 2. Retrieve *all* custom metadata entries.
            //    PdfFileInfo cannot enumerate keys, so we use the XMP helper from the
            //    Facades namespace (PdfXmpMetadata) which exposes Keys and TryGetValue.
            // -------------------------------------------------------------------
            var xmp = new PdfXmpMetadata();
            xmp.BindPdf(inputPdf);

            // Keys returns an IEnumerable<string> of all metadata keys (built‑in and custom).
            var keys = xmp.Keys;

            // -------------------------------------------------------------------
            // 3. Write the report.
            // -------------------------------------------------------------------
            using (var writer = new StreamWriter(reportPath, false, Encoding.UTF8))
            {
                writer.WriteLine("Custom PDF Metadata Report");
                writer.WriteLine($"Source PDF: {inputPdf}");
                writer.WriteLine();

                foreach (string key in keys)
                {
                    // Try to get the value; if the key cannot be read we skip it.
                    if (xmp.TryGetValue(key, out XmpValue value))
                    {
                        writer.WriteLine($"{key}: {value.ToStringValue()}");
                    }
                }
            }

            // Clean up the XMP helper.
            xmp.Close();

            Console.WriteLine($"Metadata report generated at '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
