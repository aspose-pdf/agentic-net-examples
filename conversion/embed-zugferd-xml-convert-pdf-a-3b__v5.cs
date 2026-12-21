// Embed ZUGFeRD XML and Convert PDF to PDF/A-3B
//
// Demonstrates loading a PDF, embedding a ZUGFeRD factur‑x XML file as an attachment, converting
// the document to PDF/A‑3B compliance, and saving the resulting file.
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
        const string outputPdf = "InvoiceAttachment.pdf";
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
            byte[] xmlData = File.ReadAllBytes(xmlPath);
            using (var xmlStream = new MemoryStream(xmlData))
            {
                // Create a file specification for the XML attachment
                var xmlAttachment = new FileSpecification(xmlStream, Path.GetFileName(xmlPath), "ZUGFeRD invoice data")
                {
                    MIMEType = "text/xml",
                    AFRelationship = AFRelationship.Data
                };

                // Add the XML as an embedded file (PDF/A‑3 requirement)
                doc.EmbeddedFiles.Add(xmlAttachment);
                // No need to manually add an AF entry – Aspose.PDF adds it automatically when the
                // embedded file has AFRelationship set and the document is converted to PDF/A‑3.
            }

            // Convert the document to PDF/A‑3B, logging conversion details
            using (var logStream = new FileStream(conversionLog, FileMode.Create, FileAccess.Write))
            {
                doc.Convert(logStream, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);
            }

            // Save the resulting PDF/A‑3B document
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF/A-3B file with embedded ZUGFeRD XML saved as '{outputPdf}'.");
    }
}
