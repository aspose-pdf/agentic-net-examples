// Embed ZUGFeRD XML and Convert PDF to PDF/A-3B
//
// Demonstrates loading a PDF, embedding a ZUGFeRD XML invoice as an alternative representation,
// converting the document to PDF/A‑3B compliance, and saving the resulting file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "Receipt.pdf";
        const string xmlPath = "factur-x.xml";
        const string outputPath = "Receipt_ZUGFeRD.pdf";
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
            // Read the ZUGFeRD XML payload
            byte[] xmlBytes = File.ReadAllBytes(xmlPath);
            using (MemoryStream xmlStream = new MemoryStream(xmlBytes))
            {
                // Create a file specification for the embedded XML
                var fileSpec = new FileSpecification(xmlStream, Path.GetFileName(xmlPath), "ZUGFeRD invoice data")
                {
                    MIMEType = "text/xml",
                    AFRelationship = AFRelationship.Alternative // "Alternative" representation
                };

                // Add the XML to the PDF's embedded files collection
                doc.EmbeddedFiles.Add(fileSpec);
            }

            // Convert the document to PDF/A‑3B (required for ZUGFeRD compliance)
            doc.Convert(conversionLog, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

            // Save the resulting PDF/A‑3B file
            doc.Save(outputPath);
        }

        Console.WriteLine($"ZUGFeRD PDF/A‑3B saved as '{outputPath}'.");
    }
}
