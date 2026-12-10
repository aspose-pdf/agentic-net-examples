// Move Page Origin and Apply Zoom with PdfPageEditor
//
// Demonstrates how to shift the lower‑left corner of page 2 to (0,20) by adjusting its MediaBox and
// then apply a 0.9 zoom factor using PdfPageEditor, finally saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ---------------------------------------------------------------------
        // 1. Open the document and adjust the MediaBox of page 2 (origin to 0,20)
        // ---------------------------------------------------------------------
        using (Document doc = new Document(inputPath))
        {
            const int targetPageNumber = 2; // 1‑based index

            if (targetPageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages.");
                return;
            }

            Page page = doc.Pages[targetPageNumber];
            Rectangle currentMediaBox = page.MediaBox;
            // Move lower‑left corner to (0,20) while keeping the upper‑right corner unchanged
            page.MediaBox = new Rectangle(0, 20, currentMediaBox.URX, currentMediaBox.URY);

            // ---------------------------------------------------------------
            // 2. Save the modified document to a memory stream – this will be the
            //    source for PdfPageEditor so we can apply the zoom factor.
            // ---------------------------------------------------------------
            using (MemoryStream ms = new MemoryStream())
            {
                doc.Save(ms);
                ms.Position = 0; // reset stream position for reading

                // -----------------------------------------------------------
                // 3. Apply zoom (0.9) to page 2 using PdfPageEditor.
                // -----------------------------------------------------------
                using (PdfPageEditor editor = new PdfPageEditor())
                {
                    editor.BindPdf(ms);
                    editor.ProcessPages = new int[] { targetPageNumber };
                    editor.Zoom = 0.9f; // 90% magnification
                    editor.Save(outputPath);
                }
            }
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
