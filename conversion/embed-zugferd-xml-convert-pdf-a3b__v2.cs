// Embed ZUGFeRD XML and Convert PDF to PDF/A‑3B
//
// Demonstrates loading a PDF, embedding a ZUGFeRD (Factur‑X) XML file as an alternative file,
// converting the document to PDF/A‑3B while preserving the attachment, and saving the result.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "Invoice.pdf";
        const string xmlPath = "factur-x.xml";
        const string outputPdf = "Invoice_PDF_A3B.pdf";
        const string conversionLog = "conversion_log.xml";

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

        // Load the source PDF
        using (Document doc = new Document(pdfPath))
        {
            // Read the ZUGFeRD XML file into a memory stream
            byte[] xmlBytes = File.ReadAllBytes(xmlPath);
            using (var xmlStream = new MemoryStream(xmlBytes))
            {
                // Create a file specification for the XML attachment
                var fileSpec = new FileSpecification(xmlStream, "factur-x.xml", "ZUGFeRD invoice data")
                {
                    MIMEType = "text/xml",
                    AFRelationship = AFRelationship.Data // Alternative file for PDF/A‑3 (ZUGFeRD)
                };

                // Add the specification to the document's embedded files collection
                doc.EmbeddedFiles.Add(fileSpec);

                // Convert the document to PDF/A‑3B (preserves embedded files)
                using (var logStream = new FileStream(conversionLog, FileMode.Create, FileAccess.Write))
                {
                    doc.Convert(logStream, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);
                }

                // Save the resulting PDF/A‑3B file
                doc.Save(outputPdf);
            }
        }

        Console.WriteLine($"PDF/A‑3B file saved as '{outputPdf}'.");
    }
}
