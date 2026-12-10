// Resize PDF Pages with Margins and Move Page Origin
//
// Shows how to shrink the content of pages 2‑4 to create a 7 % margin using PdfPageEditor, then
// shift the origin of page 3 by adjusting its CropBox.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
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

        // Load the document to know how many pages exist.
        using (Document doc = new Document(inputPath))
        {
            // -------------------------------------------------------------------
            // 1. Resize the contents of pages 2‑4 so that a 7 % margin appears on each side.
            //    PdfPageEditor no longer has ResizePageContent; the same effect is achieved
            //    by applying a uniform zoom (1‑2*margin) and centering the content.
            // -------------------------------------------------------------------
            int lastPage = Math.Min(4, doc.Pages.Count);
            int[] pagesToResize = Enumerable.Range(2, lastPage - 1).ToArray(); // 1‑based page numbers

            if (pagesToResize.Length > 0)
            {
                using (PdfPageEditor editor = new PdfPageEditor())
                {
                    editor.BindPdf(inputPath);
                    editor.ProcessPages = pagesToResize;
                    // 7 % margin on each side => keep 86 % of original size.
                    editor.Zoom = 0.86f;
                    // Center the shrunken content so the margin is distributed equally.
                    editor.HorizontalAlignment = HorizontalAlignment.Center;
                    editor.VerticalAlignmentType = VerticalAlignment.Center;
                    editor.Save(outputPath);
                }
            }
            else
            {
                // No pages to resize – just copy the original file.
                File.Copy(inputPath, outputPath, true);
            }

            // -------------------------------------------------------------------
            // 2. Move the origin of page 3 to (20,20).
            //    PdfPageEditor no longer provides SetPageOrigin. The same visual result
            //    can be obtained by shifting the CropBox of the page.
            // -------------------------------------------------------------------
            if (doc.Pages.Count >= 3)
            {
                // Re‑open the file that was just saved (it already contains the zoomed pages).
                using (Document outDoc = new Document(outputPath))
                {
                    Page page3 = outDoc.Pages[3];
                    double offsetX = 20.0;
                    double offsetY = 20.0;
                    // Define a new CropBox that starts at (offsetX, offsetY).
                    page3.CropBox = new Rectangle(offsetX,
                                                   offsetY,
                                                   page3.PageInfo.Width + offsetX,
                                                   page3.PageInfo.Height + offsetY);
                    outDoc.Save(outputPath);
                }
            }
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
