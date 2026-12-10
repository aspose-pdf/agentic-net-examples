// Merge Multiple PDFs from Streams
//
// Demonstrates how to ensure source PDFs exist, load them into a Stream[] array, concatenate the
// documents with PdfFileEditor, and output the merged PDF via a MemoryStream.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths to the source PDF files (replace with actual file locations)
        string[] pdfPaths = {
            "file1.pdf",
            "file2.pdf",
            "file3.pdf",
            "file4.pdf",
            "file5.pdf"
        };

        // ---------------------------------------------------------------------
        // Ensure every source PDF exists. If a file is missing we create a minimal
        // placeholder PDF so that Concatenate receives a valid stream for each
        // entry. This follows the pattern "check‑file‑exists‑before‑document‑constructor"
        // and "create‑placeholder‑pdf‑if‑missing‑before‑bind".
        // ---------------------------------------------------------------------
        foreach (var path in pdfPaths)
        {
            if (!File.Exists(path))
            {
                var placeholder = new Document();
                placeholder.Pages.Add(); // add a single blank page
                placeholder.Save(path);
            }
        }

        // ---------------------------------------------------------------------
        // Load each PDF into a MemoryStream and store the streams in a Stream[]
        // array (the requirement of the task).  The streams are later disposed
        // explicitly.
        // ---------------------------------------------------------------------
        Stream[] sourceStreams = new Stream[pdfPaths.Length];
        for (int i = 0; i < pdfPaths.Length; i++)
        {
            // File.ReadAllBytes is safe here because we have guaranteed the file
            // exists in the previous step.
            sourceStreams[i] = new MemoryStream(File.ReadAllBytes(pdfPaths[i]));
        }

        // ---------------------------------------------------------------------
        // Merge the PDFs using PdfFileEditor.Concatenate and write the result
        // to a MemoryStream.  The MemoryStream is then saved to disk (optional).
        // ---------------------------------------------------------------------
        using (var mergedStream = new MemoryStream())
        {
            var editor = new PdfFileEditor();
            editor.Concatenate(sourceStreams, mergedStream);

            // Reset the position so that any subsequent read starts at the
            // beginning of the merged document.
            mergedStream.Position = 0;

            // Optional: write the merged PDF to a physical file for verification.
            File.WriteAllBytes("merged_output.pdf", mergedStream.ToArray());

            Console.WriteLine("PDFs merged successfully into 'merged_output.pdf'.");
        }

        // ---------------------------------------------------------------------
        // Dispose the input streams now that concatenation is complete.
        // ---------------------------------------------------------------------
        foreach (var s in sourceStreams)
        {
            s.Dispose();
        }
    }
}
