// Insert Page from One PDF into Another
//
// Shows how to copy page 2 from a source PDF and insert it into a target PDF at a calculated
// position using Aspose.Pdf.Facades.PdfFileEditor.Insert, then save the resulting document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePdf = "source.pdf";   // PDF that contains the page to copy (page 2)
        const string targetPdf = "target.pdf";   // PDF into which the page will be inserted
        const string outputPdf = "output.pdf";   // Resulting PDF after insertion

        // Verify that the input files exist
        if (!File.Exists(sourcePdf))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePdf}");
            return;
        }
        if (!File.Exists(targetPdf))
        {
            Console.Error.WriteLine($"Target file not found: {targetPdf}");
            return;
        }

        // Determine the position at which to insert the new page.
        // Here we append the page after the last page of the target PDF.
        int insertPosition;
        using (Document targetDoc = new Document(targetPdf))
        {
            insertPosition = targetDoc.Pages.Count + 1; // 1‑based indexing
        }

        // PdfFileEditor does NOT implement IDisposable; do NOT wrap it in a using block.
        PdfFileEditor editor = new PdfFileEditor();

        // Insert page 2 from sourcePdf into targetPdf at the calculated position.
        // The overload expects an int[] for the target page numbers, so we wrap insertPosition in an array.
        editor.Insert(sourcePdf, 2, targetPdf, new[] { insertPosition }, outputPdf);

        Console.WriteLine($"Inserted page 2 from '{sourcePdf}' into '{targetPdf}' and saved as '{outputPdf}'.");
    }
}
