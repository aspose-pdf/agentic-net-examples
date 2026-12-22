// Export PDF Annotations to XFDF Using PdfAnnotationEditor
//
// Shows how to load a PDF, bind it to a PdfAnnotationEditor, export all annotations to an XFDF
// MemoryStream, and save the PDF back to disk.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // PdfAnnotationEditor does NOT implement IDisposable, so we manage its lifetime manually
            PdfAnnotationEditor annotEditor = new PdfAnnotationEditor();

            // Bind the loaded document to the editor
            annotEditor.BindPdf(pdfDoc);

            // Export all annotations to XFDF using a MemoryStream
            using (MemoryStream xfdfStream = new MemoryStream())
            {
                // ExportAnnotationsToXfdf exports every annotation when only the stream is supplied
                annotEditor.ExportAnnotationsToXfdf(xfdfStream);

                // Reset stream position if you need to read the XFDF data later
                xfdfStream.Position = 0;
                Console.WriteLine($"Exported XFDF size: {xfdfStream.Length} bytes");
            }

            // Save the (potentially modified) PDF back to disk
            pdfDoc.Save(outputPath);

            // Release resources held by the editor
            annotEditor.Close();
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
