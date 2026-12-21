// Embed ZUGFeRD XML into PDF and Convert to PDF/A-3B
//
// Demonstrates embedding a ZUGFeRD (Factur‑X) XML file into a PDF, setting the correct AF
// relationship, and converting the document to PDF/A‑3B compliance using Aspose.Pdf.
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
        const string outputPath = "output/Invoice_ZUGFeRD.pdf";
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

        // Ensure the output directory exists – GetDirectoryName can return null for root‑level paths.
        var outDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outDir))
            Directory.CreateDirectory(outDir);

        try
        {
            using (Document doc = new Document(pdfPath))
            {
                // Load the ZUGFeRD XML and create a FileSpecification.
                using (var xmlStream = new MemoryStream(File.ReadAllBytes(xmlPath)))
                {
                    var xmlSpec = new FileSpecification(xmlStream, "factur-x.xml", "ZUGFeRD invoice data")
                    {
                        MIMEType = "text/xml",
                        // For ZUGFeRD the relationship must be Data (not Alternative).
                        AFRelationship = AFRelationship.Data
                    };

                    // Attach the XML to the PDF.
                    doc.EmbeddedFiles.Add(xmlSpec);
                }

                // Convert the document to PDF/A‑3B. The Convert method writes a log to the supplied stream.
                using (FileStream logStream = new FileStream(conversionLog, FileMode.Create, FileAccess.Write))
                {
                    doc.Convert(logStream, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);
                }

                // Save the PDF/A‑3B compliant file.
                doc.Save(outputPath);
            }

            Console.WriteLine($"ZUGFeRD PDF/A‑3B saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
