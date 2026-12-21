// Embed ZUGFeRD XML into PDF and Convert to PDF/A-3B
//
// Demonstrates loading a PDF, embedding a ZUGFeRD XML file as an alternative attachment, converting
// the document to PDF/A‑3B while preserving the embedded file, and saving the result.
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
        const string outputPath = "VerifiedEmbed.pdf";
        const string conversionLog = "conversion_log.xml";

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

        try
        {
            // Load the original PDF
            using (Document doc = new Document(pdfPath))
            {
                // Prepare the ZUGFeRD XML as a stream and create a file specification
                using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read))
                {
                    var fileSpec = new FileSpecification(xmlStream, Path.GetFileName(xmlPath), "ZUGFeRD invoice")
                    {
                        MIMEType = "text/xml",
                        AFRelationship = AFRelationship.Alternative
                    };

                    // Add the file specification to the EmbeddedFiles collection
                    doc.EmbeddedFiles.Add(fileSpec);
                }

                // Convert to PDF/A‑3B; the embedded file will be preserved
                doc.Convert(conversionLog, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

                // Save the resulting PDF/A‑3B document
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF/A‑3B file with embedded XML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
