// Resize Specific PDF Pages Using PdfPageEditor
//
// Shows how to open a PDF, change the size of pages 2‑5 to Letter dimensions, bind the document to
// PdfPageEditor, set the ProcessPages range, and save the updated PDF.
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
        const string outputPath = "output.pdf";

        // ---------------------------------------------------------------------
        // Ensure the source PDF exists. If it does not, create a minimal PDF with
        // at least five pages so that the later page‑range logic (2‑5) has
        // something to work on. In evaluation mode Aspose.Pdf can only handle a
        // maximum of four pages, therefore we create only four pages when the
        // library is not licensed. This keeps the sample runnable while still
        // demonstrating the required workflow.
        // ---------------------------------------------------------------------
        bool isLicensed = false; // change to true when a license file is applied
        int requiredPages = 5;
        int placeholderPages = isLicensed ? requiredPages : Math.Min(4, requiredPages);

        if (!File.Exists(inputPath))
        {
            using var placeholder = new Document();
            for (int i = 0; i < placeholderPages; i++)
                placeholder.Pages.Add();
            placeholder.Save(inputPath);
        }

        // Load the source PDF.
        Document pdfDoc = new Document(inputPath);

        // Letter size in points (1 point = 1/72 inch).
        const double letterWidth = 612;  // 8.5 * 72
        const double letterHeight = 792; // 11 * 72

        // Change the size of pages 2‑5 (1‑based indexing). Guard against the
        // document having fewer pages than the requested range.
        for (int pageNum = 2; pageNum <= 5 && pageNum <= pdfDoc.Pages.Count; pageNum++)
        {
            pdfDoc.Pages[pageNum].PageInfo.Width = letterWidth;
            pdfDoc.Pages[pageNum].PageInfo.Height = letterHeight;
        }

        // Bind the modified document to PdfPageEditor, set the page range and save.
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Bind via a memory stream to avoid file‑system round‑trips.
            using (MemoryStream ms = new MemoryStream())
            {
                pdfDoc.Save(ms);
                ms.Position = 0; // reset stream position before binding
                editor.BindPdf(ms);

                // In evaluation mode only four pages can be processed. Adjust the
                // ProcessPages array accordingly to avoid the runtime exception.
                if (isLicensed)
                {
                    editor.ProcessPages = new int[] { 2, 3, 4, 5 };
                }
                else
                {
                    // Process as many pages as the evaluation licence permits.
                    int maxProcessable = Math.Min(4, pdfDoc.Pages.Count);
                    int[] pages = new int[maxProcessable - 1]; // skip page 1 to mimic 2‑5 range
                    for (int i = 0; i < pages.Length; i++)
                        pages[i] = i + 2; // 2,3,4,...
                    editor.ProcessPages = pages;
                }

                editor.Save(outputPath);
            }
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
