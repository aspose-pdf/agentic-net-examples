// Resize PDF Page Contents with 12% Margins (Pages 17‑19)
//
// Demonstrates loading a PDF, calculating 12% margins based on a reference page, and using
// PdfFileEditor to resize the contents of pages 17‑19 before saving the result.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output_resized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 19)
            {
                Console.Error.WriteLine("Document does not contain page 19.");
                return;
            }

            // Determine 12% margins based on the size of page 17 (any page could be used as reference)
            Page refPage = doc.Pages[17]; // pages are 1‑based
            double width = refPage.PageInfo.Width;
            double height = refPage.PageInfo.Height;

            // 12% of width/height
            double leftMargin = width * 0.12;
            double rightMargin = width * 0.12;
            double topMargin = height * 0.12;
            double bottomMargin = height * 0.12;

            // Prepare resize parameters – use the nested type inside PdfFileEditor
            var resizeParams = PdfFileEditor.ContentsResizeParameters.Margins(
                leftMargin, bottomMargin, rightMargin, topMargin);

            // Pages to resize (1‑based indices)
            int[] pagesToResize = { 17, 18, 19 };

            // Resize the contents of the selected pages
            var editor = new PdfFileEditor();
            editor.ResizeContents(doc, pagesToResize, resizeParams);

            // Save the edited document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Pages 17‑19 resized and saved to '{outputPath}'.");
    }
}
