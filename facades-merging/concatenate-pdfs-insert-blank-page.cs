// Concatenate PDFs and Insert a Blank Page
//
// Demonstrates how to merge multiple PDF streams using PdfFileEditor, add a placeholder PDF for
// missing files, insert a blank page after the third page, and save the result.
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
        // -----------------------------------------------------------------
        // Prepare an array of PDF streams to be concatenated.
        // If a source file does not exist we create a minimal placeholder PDF
        // in memory so the program can continue without throwing FileNotFoundException.
        // -----------------------------------------------------------------
        string[] sourceFiles = { "doc1.pdf", "doc2.pdf", "doc3.pdf" };
        Stream[] pdfStreams = new Stream[sourceFiles.Length];

        for (int i = 0; i < sourceFiles.Length; i++)
        {
            string path = sourceFiles[i];
            if (File.Exists(path))
            {
                pdfStreams[i] = File.OpenRead(path);
            }
            else
            {
                // Create a tiny one‑page PDF in memory as a placeholder.
                var placeholder = new Document();
                placeholder.Pages.Add();
                var ms = new MemoryStream();
                placeholder.Save(ms);
                ms.Position = 0;
                pdfStreams[i] = ms;
                Console.WriteLine($"Placeholder PDF created for missing file: {path}");
            }
        }

        // -----------------------------------------------------------------
        // PdfFileEditor does NOT implement IDisposable, so we instantiate it
        // without a using block.
        // -----------------------------------------------------------------
        var editor = new PdfFileEditor();

        // -----------------------------------------------------------------
        // 1) Concatenate the input streams into a single PDF held in memory.
        // 2) Reset the position of the resulting stream before the next step.
        // -----------------------------------------------------------------
        using (var concatenated = new MemoryStream())
        {
            editor.Concatenate(pdfStreams, concatenated);
            concatenated.Position = 0;

            // -----------------------------------------------------------------
            // 3) Load the concatenated PDF into a Document and insert a blank page
            //    after the third page. Document.Pages.Insert inserts a blank page
            //    *before* the supplied index, so we insert at position 4 to place it
            //    after page 3.
            // -----------------------------------------------------------------
            using (var doc = new Document(concatenated))
            {
                // Ensure there are at least three pages before inserting.
                if (doc.Pages.Count >= 3)
                {
                    doc.Pages.Insert(4); // inserts a blank page after page 3
                }
                else
                {
                    // If fewer than three pages, just add a new page at the end.
                    doc.Pages.Add();
                }

                // -----------------------------------------------------------------
                // 4) Save the final PDF to disk.
                // -----------------------------------------------------------------
                using (var outFile = File.Create("merged_with_blank.pdf"))
                {
                    doc.Save(outFile);
                }
            }
        }

        // -----------------------------------------------------------------
        // Clean up the input streams.
        // -----------------------------------------------------------------
        foreach (var s in pdfStreams)
        {
            s.Dispose();
        }

        Console.WriteLine("PDFs concatenated and blank page inserted successfully.");
    }
}
