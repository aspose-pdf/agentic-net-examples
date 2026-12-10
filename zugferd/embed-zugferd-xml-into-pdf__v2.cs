// Embed ZUGFeRD XML into a PDF without PDF/A conversion
//
// Demonstrates loading an existing PDF, creating a FileSpecification for a ZUGFeRD (Factur‑X) XML
// file, embedding it as an attached file, and saving the result as a plain PDF.
//
// Aspose.PDF for .NET 26.11.0 example (ZUGFeRD), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "Invoice.pdf";
        const string xmlPath = "factur-x.xml";
        const string outputPath = "PlainInvoice.pdf";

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

        // Load the existing PDF document
        using (Document pdfDoc = new Document(pdfPath))
        {
            // Read the XML file into a memory stream
            byte[] xmlBytes = File.ReadAllBytes(xmlPath);
            using (MemoryStream xmlStream = new MemoryStream(xmlBytes))
            {
                // Create a file specification for the ZUGFeRD XML attachment
                var xmlSpec = new FileSpecification(Path.GetFileName(xmlPath), "ZUGFeRD XML")
                {
                    Contents = xmlStream,
                    MIMEType = "text/xml",
                    AFRelationship = AFRelationship.Data // ZUGFeRD uses the Data relationship in Aspose.Pdf
                };

                // Embed the XML file into the PDF (PDF/A‑3 is not required for a plain PDF)
                pdfDoc.EmbeddedFiles.Add(xmlSpec);
            }

            // Save the modified PDF without any format conversion
            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"Plain PDF with embedded ZUGFeRD XML saved to '{outputPath}'.");
    }
}
