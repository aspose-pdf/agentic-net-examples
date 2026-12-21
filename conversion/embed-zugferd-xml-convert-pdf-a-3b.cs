// Embed ZUGFeRD XML and Convert PDF to PDF/A-3B
//
// Loads an existing PDF, embeds a ZUGFeRD (Factur‑X) XML file as an associated file with the proper
// MIME type and relationship, converts the document to PDF/A‑3B, and saves the resulting file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string pdfPath = "Invoice.pdf";
        const string xmlPath = "factur-x.xml";
        const string outputPath = "Invoice_ZUGFeRD.pdf";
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
            // Embed the ZUGFeRD XML as an associated file (AF)
            using (FileStream xmlStream = File.OpenRead(xmlPath))
            {
                // FileSpecification(stream, name, description)
                FileSpecification fileSpec = new FileSpecification(xmlStream, "factur-x.xml", "ZUGFeRD invoice data")
                {
                    MIMEType = "text/xml",
                    // Use the enum value for an alternative file (ZUGFeRD requirement)
                    AFRelationship = AFRelationship.Alternative
                };

                // Add the file specification to the document's embedded files collection
                doc.EmbeddedFiles.Add(fileSpec);
            }

            // Convert the document to PDF/A‑3B (required for embedded files)
            // The Convert method expects a Stream for the conversion log
            using (FileStream logStream = new FileStream(conversionLog, FileMode.Create, FileAccess.Write))
            {
                doc.Convert(logStream, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);
            }

            // Save the resulting PDF/A‑3B file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF/A‑3B with ZUGFeRD embedded saved to '{outputPath}'.");
    }
}
