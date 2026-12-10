// Extract Stamp Image from PDF Page
//
// Shows how to bind a PDF with PdfContentEditor, retrieve stamp annotations on a given page, and
// save the stamp's image to an external file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outImage = "stamp_page6.png";
        const int pageIndex = 6; // 1‑based page number

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Bind the PDF file to the editor.
            var editor = new PdfContentEditor();
            editor.BindPdf(pdfPath);

            // Get total page count via PdfFileInfo (PdfContentEditor has no GetPageCount).
            var info = new PdfFileInfo(pdfPath);
            int totalPages = info.NumberOfPages;
            info.Close();

            // Verify the requested page exists.
            if (pageIndex < 1 || pageIndex > totalPages)
            {
                Console.Error.WriteLine($"Page {pageIndex} is out of range (1‑{totalPages}).");
                editor.Close();
                return;
            }

            // Retrieve all stamp annotations on the specified page.
            StampInfo[] stamps = editor.GetStamps(pageIndex);

            if (stamps == null || stamps.Length == 0)
            {
                Console.WriteLine($"No stamps found on page {pageIndex}.");
                editor.Close();
                return;
            }

            // Extract the first stamp's image and save it.
            using (System.Drawing.Image img = stamps[0].Image)
            {
                img.Save(outImage);
                Console.WriteLine($"Stamp image saved to '{outImage}'.");
            }

            // Close the editor when finished.
            editor.Close();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
