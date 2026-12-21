// Embed ZUGFeRD XML and Convert PDF to PDF/A-3B
//
// Demonstrates how to embed a ZUGFeRD (Factur‑X) XML file into a PDF, convert the document to
// PDF/A‑3B for compliance, and save the resulting file.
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
        const string outputPath = "CompliantInvoice.pdf";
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
                // Load the ZUGFeRD XML and create a FileSpecification for it
                byte[] xmlBytes = File.ReadAllBytes(xmlPath);
                using (MemoryStream xmlStream = new MemoryStream(xmlBytes))
                {
                    var fileSpec = new FileSpecification(xmlStream, Path.GetFileName(xmlPath), "ZUGFeRD invoice data")
                    {
                        MIMEType = "text/xml",
                        AFRelationship = AFRelationship.Data
                    };
                    // Optional: set modification date metadata
                    fileSpec.Params.ModDate = DateTime.UtcNow;

                    // Add the specification to the EmbeddedFiles collection
                    doc.EmbeddedFiles.Add(fileSpec);
                }

                // Convert the document to PDF/A‑3B (required for ZUGFeRD compliance)
                doc.Convert(logPath, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

                // Save the PDF/A‑3B compliant document
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF/A‑3B compliant file saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
