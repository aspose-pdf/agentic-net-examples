// Attach File and Convert PDF to PDF/A-3a with Auto‑Tagging
//
// The example demonstrates embedding an external file into a PDF, enabling auto‑tagging, converting
// the document to PDF/A‑3a format with a conversion log, and saving the resulting file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf      = "input.pdf";
        const string outputPdf     = "output_pdfa3a.pdf";
        const string attachment    = "attachment.txt";
        const string conversionLog = "conversion_log.xml";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(attachment))
        {
            Console.Error.WriteLine($"Attachment file not found: {attachment}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Attach an external file to the PDF using the EmbeddedFiles collection
            var fileSpec = new FileSpecification(Path.GetFileName(attachment))
            {
                // Load the file content into a memory stream
                Contents = new MemoryStream(File.ReadAllBytes(attachment))
            };
            doc.EmbeddedFiles.Add(fileSpec);

            // Enable auto‑tagging globally (static setting)
            AutoTaggingSettings.Default.EnableAutoTagging = true;

            // Convert the document to PDF/A‑3a (PDF_A_3A) format
            // The log file records any conversion issues
            doc.Convert(conversionLog, PdfFormat.PDF_A_3A, ConvertErrorAction.Delete);

            // Save the resulting PDF/A‑3a document
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF/A‑3a file saved to '{outputPdf}'.");
    }
}
