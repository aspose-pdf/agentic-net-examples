// Embed ZUGFeRD XML and Convert PDF to PDF/A‑3B
//
// Demonstrates how to embed a ZUGFeRD (Factur‑X) XML file as an associated file in a PDF, then
// convert the document to PDF/A‑3B while automatically removing non‑compliant elements.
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
        const string outputPath = "CleanedInvoice.pdf";
        const string logPath = "conversion_log.xml";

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

        try
        {
            using (Document doc = new Document(pdfPath))
            {
                // Embed ZUGFeRD XML as an associated file (AF) with MIME type text/xml
                using (FileStream xmlStream = File.OpenRead(xmlPath))
                {
                    var fileSpec = new FileSpecification(xmlStream, "factur-x.xml", "ZUGFeRD invoice data")
                    {
                        MIMEType = "text/xml",
                        AFRelationship = AFRelationship.Data
                    };
                    doc.EmbeddedFiles.Add(fileSpec);
                }

                // Convert to PDF/A‑3B, automatically removing non‑compliant elements
                doc.Convert(logPath, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

                // Save the cleaned PDF/A‑3B document
                doc.Save(outputPath);
            }

            Console.WriteLine($"Cleaned PDF/A‑3B saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
