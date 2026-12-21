// Embed ZUGFeRD XML and Convert PDF to PDF/A-3B
//
// Loads an existing PDF, embeds a ZUGFeRD XML file as an associated file, converts the document to
// PDF/A‑3B while preserving the original page order, and saves the result.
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
        const string outputPath = "OrderedInvoice.pdf";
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

        // Load the original PDF (pages remain in original order)
        using (Document doc = new Document(pdfPath))
        {
            // Create a FileSpecification for the ZUGFeRD XML attachment
            var xmlSpec = new FileSpecification(xmlPath, "ZUGFeRD invoice data")
            {
                MIMEType = "text/xml",
                AFRelationship = AFRelationship.Data
            };

            // Add the XML file to the PDF's embedded files collection
            doc.EmbeddedFiles.Add(xmlSpec);

            // Convert the document to PDF/A‑3B (preserves page order)
            doc.Convert(conversionLog, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

            // Save the resulting PDF/A‑3B file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF/A‑3B file with embedded ZUGFeRD XML saved as '{outputPath}'.");
    }
}
