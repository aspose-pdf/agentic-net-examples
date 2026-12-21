// Embed ZUGFeRD XML and Convert PDF to PDF/A-3B
//
// The example loads an existing PDF, embeds a ZUGFeRD factur‑x XML file as an attached file,
// converts the document to PDF/A‑3B compliance, and saves it with a timestamped filename.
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

        // Load the existing PDF document
        using (Document doc = new Document(pdfPath))
        {
            // Embed the ZUGFeRD XML as an attached file with AF relationship "Data"
            using (FileStream xmlStream = File.OpenRead(xmlPath))
            {
                var fileSpec = new FileSpecification(xmlStream, "factur-x.xml", "ZUGFeRD invoice data")
                {
                    MIMEType = "text/xml",
                    AFRelationship = AFRelationship.Data
                };
                doc.EmbeddedFiles.Add(fileSpec);
            }

            // Convert the document to PDF/A‑3B (required for ZUGFeRD compliance)
            string logPath = "conversion.log"; // optional conversion log
            doc.Convert(logPath, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

            // Create output filename with a timestamp suffix (yyyyMMdd)
            string timestamp = DateTime.Now.ToString("yyyyMMdd");
            string outputPath = $"Invoice_{timestamp}.pdf";

            // Save the PDF/A‑3B document
            doc.Save(outputPath);
            Console.WriteLine($"Saved PDF/A-3B as '{outputPath}'.");
        }
    }
}
