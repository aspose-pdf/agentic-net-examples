// Embed ZUGFeRD XML into PDF and Convert to PDF/A‑3B
//
// Demonstrates loading a PDF, attaching a ZUGFeRD XML file as an embedded alternative
// representation, converting the document to PDF/A‑3B, and saving it with a validated .pdf name.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "Invoice.pdf";
        const string xmlPath = "factur-x.xml";
        const string outputPdfPath = "NamingChecked.pdf";

        // Verify input files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"ZUGFeRD XML not found: {xmlPath}");
            return;
        }

        // Simple naming convention check: output must end with .pdf (case‑insensitive)
        if (!outputPdfPath.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine("Output file name does not follow the required .pdf naming convention.");
            return;
        }

        // Load the PDF
        using (Document doc = new Document(inputPdfPath))
        {
            // Create a file specification for the XML attachment
            FileSpecification xmlSpec = new FileSpecification(xmlPath)
            {
                Description = "ZUGFeRD invoice data",
                MIMEType = "text/xml",
                AFRelationship = AFRelationship.Alternative // Alternative representation for ZUGFeRD
            };

            // Add the XML as an embedded file (AF entry) – required for PDF/A‑3
            doc.EmbeddedFiles.Add(xmlSpec);

            // Convert the document to PDF/A‑3B (the format that supports embedded files)
            using (MemoryStream pdfAStream = new MemoryStream())
            {
                doc.Convert(pdfAStream, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);
                pdfAStream.Position = 0;
                File.WriteAllBytes(outputPdfPath, pdfAStream.ToArray());
            }
        }

        Console.WriteLine($"PDF/A‑3B file saved as '{outputPdfPath}'.");
    }
}
