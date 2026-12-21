// Embed ZUGFeRD XML and Convert PDF to PDF/A-3B
//
// The example loads an existing PDF, embeds a Factur‑X XML file as an associated file (ZUGFeRD)
// with the proper MIME type, converts the document to PDF/A‑3B compliance, and saves the resulting
// file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "Invoice.pdf";
        const string xmlPath = "factur-x.xml";
        const string outputPath = "output/Invoice_ZUGFeRD.pdf";
        const string conversionLog = "conversion_log.xml";

        // Verify input files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML not found: {xmlPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? string.Empty);

        // Load the source PDF
        using (Document doc = new Document(pdfPath))
        {
            // Embed the Factur‑X XML as an associated file (AF) with MIME type text/xml
            using (FileStream xmlStream = File.OpenRead(xmlPath))
            {
                // FileSpecification(Stream, name, description) constructor
                var xmlSpec = new FileSpecification(xmlStream, Path.GetFileName(xmlPath), "ZUGFeRD invoice data")
                {
                    MIMEType = "text/xml",
                    AFRelationship = AFRelationship.Data
                };
                doc.EmbeddedFiles.Add(xmlSpec);
            }

            // Convert the document to PDF/A‑3B (PDF/A‑3 with B conformance)
            doc.Convert(conversionLog, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

            // Save the resulting PDF/A‑3B file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF/A‑3B with embedded ZUGFeRD XML saved to '{outputPath}'.");
    }
}
