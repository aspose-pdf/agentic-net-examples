// Embed ZUGFeRD XML and Convert PDF to PDF/A-3B
//
// Demonstrates loading a PDF, embedding a ZUGFeRD‑compliant XML invoice as an attached file,
// converting the document to PDF/A‑3B, and saving the result.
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
        const string inputPdfPath = "Order.pdf";
        const string xmlToEmbedPath = "factur-x.xml";
        const string outputPdfPath = "OrderConverted.pdf";
        const string conversionLogPath = "conversion_log.xml";

        // Verify input files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(xmlToEmbedPath))
        {
            Console.Error.WriteLine($"XML not found: {xmlToEmbedPath}");
            return;
        }

        // Load the source PDF
        using (Document doc = new Document(inputPdfPath))
        {
            // Read the XML file to embed
            byte[] xmlBytes = File.ReadAllBytes(xmlToEmbedPath);

            // Create a FileSpecification for the XML and set required properties for ZUGFeRD
            using (var xmlStream = new MemoryStream(xmlBytes))
            {
                var fileSpec = new FileSpecification(xmlStream, Path.GetFileName(xmlToEmbedPath), "ZUGFeRD invoice data")
                {
                    MIMEType = "text/xml",
                    AFRelationship = AFRelationship.Data
                };

                // Add the file specification to the document's EmbeddedFiles collection
                doc.EmbeddedFiles.Add(fileSpec);
            }

            // Convert the document to PDF/A‑3B (required for ZUGFeRD compliance)
            using (var logStream = new FileStream(conversionLogPath, FileMode.Create, FileAccess.Write))
            {
                doc.Convert(logStream, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);
            }

            // Save the resulting PDF/A‑3B file
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF/A‑3B file saved as '{outputPdfPath}'.");
    }
}
