// Embed ZUGFeRD XML and Convert PDF to PDF/A-3B
//
// The example loads a PDF invoice, embeds a ZUGFeRD factur‑x XML file as an associated file,
// removes non‑compliant elements, and converts the document to PDF/A‑3B, saving the cleaned result.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string pdfPath = "Invoice.pdf";
        const string xmlPath = "factur-x.xml";
        const string outputPath = "CleanedInvoice2.pdf";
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
                // Embed ZUGFeRD XML as an associated file (AF Alternative)
                using (FileStream xmlStream = File.OpenRead(xmlPath))
                {
                    var fileSpec = new FileSpecification(xmlStream, "factur-x.xml", "ZUGFeRD invoice data")
                    {
                        MIMEType = "text/xml",
                        AFRelationship = AFRelationship.Alternative
                    };
                    doc.EmbeddedFiles.Add(fileSpec);
                }

                // Remove page annotations that could break PDF/A‑3B compliance
                foreach (Page page in doc.Pages)
                {
                    page.Annotations.Clear();
                }

                // Remove document‑level open action (JavaScript) if present
                doc.OpenAction = null;

                // Convert the document to PDF/A‑3B, deleting non‑compliant elements
                doc.Convert(logPath, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);

                // Save the cleaned PDF/A‑3B document
                doc.Save(outputPath);
            }

            Console.WriteLine($"Cleaned PDF/A‑3B saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
