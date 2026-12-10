// Rotate Selected PDF Pages Using PdfFileStamp
//
// Shows how to bind a PDF, create a stamp from existing pages, rotate specific pages by 45 degrees,
// and save the modified document with Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "textRotatedSel.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Pages to rotate – 1‑based indexing as required by Aspose.Pdf
        int[] pagesToRotate = { 1, 3, 5 }; // adjust as needed

        // Get total page count safely (PdfFileStamp has no GetPageCount)
        int totalPages;
        var info = new PdfFileInfo(inputPdf);
        totalPages = info.NumberOfPages;
        info.Close();

        using (var fileStamp = new PdfFileStamp())
        {
            // Bind the source PDF that will be modified
            fileStamp.BindPdf(inputPdf);

            foreach (int pageNumber in pagesToRotate)
            {
                if (pageNumber < 1 || pageNumber > totalPages)
                {
                    Console.WriteLine($"Page {pageNumber} is out of range and will be skipped.");
                    continue;
                }

                // Create a stamp that uses the same page as its content
                var stamp = new Aspose.Pdf.Facades.Stamp();
                stamp.BindPdf(inputPdf, pageNumber); // source page for the stamp
                stamp.Rotation = 45;                 // rotate 45 degrees
                stamp.IsBackground = false;          // place on top of existing content
                stamp.Pages = new[] { pageNumber };  // apply only to the current page

                // Apply the stamp (rotation) to the document
                fileStamp.AddStamp(stamp);
            }

            // Save the resulting PDF
            fileStamp.Save(outputPdf);
        }

        Console.WriteLine($"Rotated PDF saved to '{outputPdf}'.");
    }
}
