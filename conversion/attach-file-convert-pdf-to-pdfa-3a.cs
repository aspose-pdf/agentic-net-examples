// Attach File and Convert PDF to PDF/A‑3a
//
// Demonstrates embedding an external file into a PDF, converting the document to PDF/A‑3a
// compliance, and saving the result using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";          // source PDF
        const string attachedFile = "attachment.txt"; // file to embed
        const string outputPdf = "output_pdfa3a.pdf"; // result PDF/A‑3a
        const string logFile = "conversion_log.xml"; // conversion log

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Source PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(attachedFile))
        {
            Console.Error.WriteLine($"Attachment file not found: {attachedFile}");
            return;
        }

        try
        {
            // Load the source PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Embed a file into the PDF using the EmbeddedFiles collection
                var fileSpec = new FileSpecification(Path.GetFileName(attachedFile));
                fileSpec.Contents = new MemoryStream(File.ReadAllBytes(attachedFile));
                doc.EmbeddedFiles.Add(fileSpec);

                // Convert the document to PDF/A‑3a.
                // The Convert method writes a conversion log (required by the API) and
                // the target format is specified via the PdfFormat enum.
                doc.Convert(logFile, PdfFormat.PDF_A_3A, ConvertErrorAction.Delete);

                // Save the converted PDF/A‑3a document.
                doc.Save(outputPdf);
            }

            Console.WriteLine($"PDF/A‑3a file saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
