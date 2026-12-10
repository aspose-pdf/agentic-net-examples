// Merge PDFs into MemoryStream using PdfFileEditor
//
// Shows how to concatenate two PDF files directly into a MemoryStream with
// Aspose.Pdf.Facades.PdfFileEditor, keeping the merged document in memory for further use.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF file paths – adjust as needed
        const string pdfPath1 = "file1.pdf";
        const string pdfPath2 = "file2.pdf";

        // Verify that the source files exist
        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or more input PDF files were not found.");
            return;
        }

        // Open the source PDFs as read‑only streams.
        // The streams are disposed after the concatenation is finished.
        using (FileStream src1 = new FileStream(pdfPath1, FileMode.Open, FileAccess.Read))
        using (FileStream src2 = new FileStream(pdfPath2, FileMode.Open, FileAccess.Read))
        {
            // Array of source streams required by PdfFileEditor.Concatenate
            Stream[] sourceStreams = new Stream[] { src1, src2 };

            // MemoryStream that will hold the merged PDF in memory
            MemoryStream mergedPdf = new MemoryStream();

            // PdfFileEditor does NOT implement IDisposable – do NOT wrap it in a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Perform the concatenation; the result is written into mergedPdf
            editor.Concatenate(sourceStreams, mergedPdf);

            // Reset the position so the stream can be read from the beginning
            mergedPdf.Position = 0;

            // Example: write the merged PDF to a file (optional)
            const string outputPath = "merged.pdf";
            using (FileStream outFile = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                mergedPdf.CopyTo(outFile);
            }

            // At this point mergedPdf still contains the merged document in memory
            // It can be passed to other APIs, sent over a network, etc.
            Console.WriteLine($"PDFs merged successfully. Output written to '{outputPath}'.");
        }
    }
}