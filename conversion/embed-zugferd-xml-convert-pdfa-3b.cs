// Embed ZUGFeRD XML and Convert PDF to PDF/A-3B
//
// Demonstrates how to attach a ZUGFeRD XML file to a PDF, convert the document to PDF/A‑3B
// compliance, and save the resulting file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "Order.pdf";
        const string xmlPath = "factur-x.xml";
        const string outputPath = "Order_ZUGFeRD.pdf";
        const string conversionLog = "conversion.log";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML metadata not found: {xmlPath}");
            return;
        }

        using (Document doc = new Document(pdfPath))
        {
            // Create a FileSpecification for the ZUGFeRD XML metadata
            using (FileStream xmlStream = File.OpenRead(xmlPath))
            {
                var fileSpec = new FileSpecification(xmlStream, "factur-x.xml", "ZUGFeRD invoice data")
                {
                    MIMEType = "text/xml",
                    AFRelationship = AFRelationship.Data
                };

                // Attach the specification to the PDF
                doc.EmbeddedFiles.Add(fileSpec);
            }

            // Convert the document to PDF/A‑3B (required for ZUGFeRD compliance)
            doc.Convert(conversionLog, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

            // Save the resulting PDF/A‑3B file with the embedded ZUGFeRD XML
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF/A‑3B with ZUGFeRD metadata saved to '{outputPath}'.");
    }
}
