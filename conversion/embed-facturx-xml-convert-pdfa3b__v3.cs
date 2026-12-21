// Embed Factur‑X XML and Convert PDF to PDF/A‑3B (ZUGFeRD)
//
// Demonstrates loading a PDF, embedding a Factur‑X (ZUGFeRD) XML file as an associated file,
// converting the document to PDF/A‑3B, and saving the result.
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
        const string outputPath = "ZUGFeRD_Invoice.pdf";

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
            // Load the source PDF
            using (Document doc = new Document(pdfPath))
            {
                // Create a FileSpecification for the Factur‑X XML and add it to EmbeddedFiles
                using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read))
                {
                    var fileSpec = new FileSpecification(xmlStream, "factur-x.xml", "ZUGFeRD invoice data")
                    {
                        MIMEType = "text/xml",
                        AFRelationship = AFRelationship.Data
                    };
                    doc.EmbeddedFiles.Add(fileSpec);
                }

                // Convert the document to PDF/A‑3B (required for ZUGFeRD compliance)
                using (MemoryStream converted = new MemoryStream())
                {
                    doc.Convert(converted, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);
                    // Save the converted PDF/A‑3B file
                    File.WriteAllBytes(outputPath, converted.ToArray());
                }
            }

            Console.WriteLine($"PDF/A‑3B with embedded ZUGFeRD XML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
