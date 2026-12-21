// Embed Factur‑X XML and Convert PDF to PDF/A‑3B
//
// The example loads a PDF, embeds an XML file (Factur‑X) as an alternative embedded file with a
// custom description, converts the document to PDF/A‑3B compliance, and saves the resulting file.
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
        const string outputPath = "CustomDesc.pdf";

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

        // Load the source PDF
        using (Document doc = new Document(pdfPath))
        {
            // Create a FileSpecification for the XML to embed
            var fileSpec = new FileSpecification(xmlPath, "Invoice metadata")
            {
                // Set the AF relationship required for PDF/A‑3 (Alternative)
                AFRelationship = AFRelationship.Alternative
            };

            // Add the specification to the document's embedded files collection
            doc.EmbeddedFiles.Add(fileSpec);

            // Convert the document to PDF/A‑3B. The conversion modifies the document in‑memory.
            // The Convert method requires an output stream, but the stream content is not used afterwards.
            using (var dummyStream = new MemoryStream())
            {
                doc.Convert(dummyStream, PdfFormat.PDF_A_3B, ConvertErrorAction.Delete);
            }

            // Save the resulting PDF/A‑3B file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF/A‑3B file saved as '{outputPath}'.");
    }
}
