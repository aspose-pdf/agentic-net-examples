// Embed ZUGFeRD XML and Convert PDF to PDF/A-3B
//
// Demonstrates loading a PDF, embedding a ZUGFeRD (Factur‑X) XML file as an associated file,
// converting the document to PDF/A‑3B compliance, and saving the result to a different directory.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Input files
        string inputPdfPath = "Invoice.pdf";
        string xmlFilePath   = "factur-x.xml";

        // Output location
        string outputDirectory = "output";
        string outputPdfPath   = Path.Combine(outputDirectory, "InvoiceFinal.pdf");
        string conversionLogPath = Path.Combine(outputDirectory, "conversion_log.xml");

        // Verify input files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(xmlFilePath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlFilePath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDirectory);

        // Load the source PDF
        using (Document doc = new Document(inputPdfPath))
        {
            // Create a FileSpecification for the ZUGFeRD XML using a stream constructor
            using (var xmlStream = new MemoryStream(File.ReadAllBytes(xmlFilePath)))
            {
                var fileSpec = new FileSpecification(xmlStream, "factur-x.xml", "ZUGFeRD invoice data")
                {
                    MIMEType = "text/xml",
                    AFRelationship = AFRelationship.Data // "Data" is the enum value used for associated files in PDF/A‑3
                };

                // Add the file specification to the EmbeddedFiles collection
                doc.EmbeddedFiles.Add(fileSpec);
            }

            // Convert the document to PDF/A‑3B (required for ZUGFeRD compliance)
            using (var logStream = new FileStream(conversionLogPath, FileMode.Create, FileAccess.Write))
            {
                doc.Convert(logStream, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);
            }

            // Save the final PDF/A‑3B file
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF/A‑3B file saved to: {outputPdfPath}");
    }
}
