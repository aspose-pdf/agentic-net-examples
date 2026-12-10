// Concatenate PDFs Using FileStream and MemoryStream
//
// Shows how to open two PDF files with FileStream, merge them using
// Aspose.Pdf.Facades.PdfFileEditor, and store the result in a MemoryStream for further processing
// or saving.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths to the source PDF files
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";

        // Verify that source files exist
        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both source PDF files were not found.");
            return;
        }

        // Open the source PDFs via FileStream (read‑only)
        using (FileStream fs1 = new FileStream(pdfPath1, FileMode.Open, FileAccess.Read))
        using (FileStream fs2 = new FileStream(pdfPath2, FileMode.Open, FileAccess.Read))
        {
            // MemoryStream will receive the concatenated PDF
            using (MemoryStream outputMs = new MemoryStream())
            {
                // PdfFileEditor does NOT implement IDisposable – do NOT wrap it in a using block
                PdfFileEditor editor = new PdfFileEditor();

                // Concatenate the two input streams into the output MemoryStream
                editor.Concatenate(new Stream[] { fs1, fs2 }, outputMs);

                // Reset the position so the stream can be read from the beginning
                outputMs.Position = 0;

                // Example usage: write the concatenated PDF to a file
                const string mergedPath = "merged.pdf";
                using (FileStream resultFs = new FileStream(mergedPath, FileMode.Create, FileAccess.Write))
                {
                    outputMs.CopyTo(resultFs);
                }

                // At this point, outputMs contains the merged PDF and can be used elsewhere
                Console.WriteLine($"PDFs concatenated successfully. Output saved to '{mergedPath}'.");
            }
        }
    }
}