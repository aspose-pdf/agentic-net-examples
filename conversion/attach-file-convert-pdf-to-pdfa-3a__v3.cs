// Attach File and Convert PDF to PDF/A‑3a with Font Substitution
//
// Demonstrates attaching a file to a PDF page, configuring a simple font substitution, and
// converting the document to PDF/A‑3a format using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text; // needed for FontRepository and SimpleFontSubstitution

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string attachmentFilePath = "attachment.txt";
        const string outputPdfPath = "output_pdfa3a.pdf";
        const string conversionLogPath = "conversion_log.xml";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(attachmentFilePath))
        {
            Console.Error.WriteLine($"Attachment file not found: {attachmentFilePath}");
            return;
        }

        // Register a simple font substitution (fallback to Arial for any missing font)
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Arial"));

        // Load the source PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Attach a file to the first page
            Page page = doc.Pages[1];
            var rect = new Aspose.Pdf.Rectangle(100, 700, 120, 720);

            FileSpecification fileSpec = new FileSpecification(attachmentFilePath)
            {
                Description = "Attached file"
            };

            FileAttachmentAnnotation fileAnnot = new FileAttachmentAnnotation(page, rect, fileSpec);
            page.Annotations.Add(fileAnnot);

            // Convert to PDF/A‑3a using the Document.Convert overload.
            // The Convert method writes a log file and allows us to specify error‑handling behaviour.
            doc.Convert(conversionLogPath, PdfFormat.PDF_A_3A, ConvertErrorAction.Delete);

            // Save the resulting PDF/A‑3a document
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF/A‑3a file saved to '{outputPdfPath}'.");
    }
}
