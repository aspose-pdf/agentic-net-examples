// Set Ledger Size and Center Vertical Alignment for Page 48
//
// Demonstrates how to change page 48 to Ledger (11" x 17") size using the Document API, then apply
// a vertical center alignment with PdfPageEditor, and save the result.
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
        const string tempPath = "temp.pdf"; // intermediate file for page‑size change

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ---------------------------------------------------------------------
        // 1️⃣ Change the size of page 48 to Ledger (11" x 17" = 792 x 1224 points).
        //    PdfPageEditor does not expose a SetPageSize method, so we use the
        //    high‑level Document API, then save the document to a temporary file.
        // ---------------------------------------------------------------------
        Document doc = new Document(inputPath);
        if (doc.Pages.Count < 48)
        {
            Console.Error.WriteLine("The document has fewer than 48 pages.");
            return;
        }
        // Ledger size in points (width x height). 1 inch = 72 points.
        const float ledgerWidth = 1224f; // 17 * 72
        const float ledgerHeight = 792f; // 11 * 72
        doc.Pages[48].SetPageSize(ledgerWidth, ledgerHeight);
        doc.Save(tempPath);

        // ---------------------------------------------------------------------
        // 2️⃣ Apply vertical alignment (Center) to page 48 using PdfPageEditor.
        //    The editor works with the ProcessPages property (1‑based indexing).
        // ---------------------------------------------------------------------
        PdfPageEditor editor = new PdfPageEditor();
        editor.BindPdf(tempPath);
        editor.ProcessPages = new int[] { 48 };               // target page
        editor.VerticalAlignmentType = VerticalAlignment.Center; // center vertically
        editor.Save(outputPath);

        // Clean up the temporary file.
        try { File.Delete(tempPath); } catch { /* ignore */ }

        Console.WriteLine($"Page 48 updated and saved to '{outputPath}'.");
    }
}
