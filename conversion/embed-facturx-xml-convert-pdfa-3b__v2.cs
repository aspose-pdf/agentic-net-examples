// Embed ZUGFeRD XML and Convert PDF to PDF/A-3B
//
// Demonstrates loading a PDF, embedding a ZUGFeRD (Factur‑X) XML file as an alternative attachment,
// converting the document to PDF/A‑3B compliance, and saving the result using relative paths.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input files (relative to the executable working directory)
        const string pdfPath   = "Invoice.pdf";
        const string xmlPath   = "factur-x.xml";
        const string outputDir = "./output";
        const string outputPdf = "./output/InvoiceRel.pdf";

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

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF, embed the ZUGFeRD XML, convert to PDF/A‑3B and save
        using (Document doc = new Document(pdfPath))
        {
            // Read XML content
            byte[] xmlBytes = File.ReadAllBytes(xmlPath);

            // Create a FileSpecification for the attachment using the stream‑based constructor
            using (var xmlStream = new MemoryStream(xmlBytes))
            {
                var fileSpec = new FileSpecification(xmlStream, Path.GetFileName(xmlPath), "ZUGFeRD invoice data")
                {
                    MIMEType      = "application/xml",   // correct property name
                    AFRelationship = AFRelationship.Alternative // enum, not a string
                };
                // Add the attachment to the PDF (required for PDF/A‑3)
                doc.EmbeddedFiles.Add(fileSpec);
            }

            // Convert the document to PDF/A‑3B. A dummy log stream is supplied because the overload requires it.
            using (var logStream = new MemoryStream())
            {
                doc.Convert(logStream, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);
            }

            // Save the resulting PDF/A‑3B file using the relative path
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF/A‑3B file saved to '{outputPdf}'.");
    }
}
