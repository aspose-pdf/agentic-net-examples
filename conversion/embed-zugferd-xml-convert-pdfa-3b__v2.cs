// Embed ZUGFeRD XML and Convert PDF to PDF/A-3B
//
// Loads an invoice PDF, embeds a ZUGFeRD XML file as an associated file, converts the document to
// PDF/A‑3B compliance, and saves the resulting PDF.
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
        const string outputPath = "EmbedThenConvert.pdf";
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

        // Load the PDF
        using (Document doc = new Document(pdfPath))
        {
            // Create a FileSpecification for the ZUGFeRD XML
            var fileSpec = new FileSpecification(xmlPath, "ZUGFeRD invoice data")
            {
                MIMEType = "text/xml",
                AFRelationship = AFRelationship.Data // ZUGFeRD requires an embedded file relationship
            };

            // Add the specification to the document's embedded files collection
            doc.EmbeddedFiles.Add(fileSpec);

            // Convert the document to PDF/A‑3B (required for embedded files to be ZUGFeRD‑compliant)
            using (FileStream logStream = new FileStream(conversionLog, FileMode.Create, FileAccess.Write))
            {
                doc.Convert(logStream, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);
            }

            // Save the resulting PDF/A‑3B file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Embedded XML and converted to PDF/A‑3B saved as '{outputPath}'.");
    }
}
