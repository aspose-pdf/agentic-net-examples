// Embed ZUGFeRD XML and Convert PDF to PDF/A-3B
//
// The example loads an existing PDF, embeds a ZUGFeRD (Factur‑X) XML file as an associated file,
// converts the document to PDF/A‑3B compliance, and saves the resulting file.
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
        const string outputPath = "ConformanceSet.pdf";
        const string logPath = "conversion.log";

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
            // Create a file specification for the ZUGFeRD XML and add it to the EmbeddedFiles collection
            var fileSpec = new FileSpecification(xmlPath, "ZUGFeRD invoice data")
            {
                MIMEType = "text/xml",
                AFRelationship = AFRelationship.Data
            };
            doc.EmbeddedFiles.Add(fileSpec);

            // Convert the document to PDF/A‑3B (this also registers the embedded file for PDF/A‑3 compliance)
            using (var logStream = new FileStream(logPath, FileMode.Create, FileAccess.Write))
            {
                doc.Convert(logStream, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);
            }

            // Save the resulting PDF/A‑3B file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF/A‑3B file saved as '{outputPath}'.");
    }
}
