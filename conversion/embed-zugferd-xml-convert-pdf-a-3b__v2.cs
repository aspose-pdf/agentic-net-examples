// Embed Factur‑X XML into PDF and Convert to PDF/A‑3B
//
// Shows how to load a PDF, embed a ZUGFeRD Factur‑X XML file as an associated file, convert the
// document to PDF/A‑3B compliance, and save the resulting file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath    = "Invoice.pdf";
        const string xmlPath    = "factur-x.xml";
        const string outputPath = "EmbeddedThenConverted.pdf";
        const string logPath    = "conversion_log.xml";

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
                // Embed the ZUGFeRD Factur‑X XML as an associated file (AF)
                using (FileStream xmlStream = File.OpenRead(xmlPath))
                {
                    var fileSpec = new FileSpecification(xmlStream, "factur-x.xml", "ZUGFeRD Factur‑X")
                    {
                        MIMEType      = "text/xml",
                        AFRelationship = AFRelationship.Data // ZUGFeRD requires an associated file
                    };

                    // Add the file specification to the EmbeddedFiles collection
                    doc.EmbeddedFiles.Add(fileSpec);
                }

                // Convert the document to PDF/A‑3B (required for embedded files)
                doc.Convert(logPath, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

                // Save the resulting PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Successfully created '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
