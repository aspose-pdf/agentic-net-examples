// Merge PDFs with Unique Form Fields and Add a Text Stamp
//
// Demonstrates how to concatenate two PDF files while keeping form fields unique, then adds a
// "Confidential" text stamp to the last page of the merged document and saves the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Input PDF files to concatenate
        const string firstPdf  = "file1.pdf";
        const string secondPdf = "file2.pdf";

        // Temporary merged file and final output file
        const string mergedPdf = "merged.pdf";
        const string finalPdf  = "final.pdf";

        // Verify source files exist
        if (!File.Exists(firstPdf))
        {
            Console.Error.WriteLine($"Source not found: {firstPdf}");
            return;
        }
        if (!File.Exists(secondPdf))
        {
            Console.Error.WriteLine($"Source not found: {secondPdf}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Concatenate PDFs using PdfFileEditor with KeepFieldsUnique
        // ------------------------------------------------------------
        PdfFileEditor editor = new PdfFileEditor();
        editor.KeepFieldsUnique = true;               // ensure form fields remain unique after merge
        editor.Concatenate(firstPdf, secondPdf, mergedPdf);

        // ------------------------------------------------------------
        // 2. Load the merged PDF, add a text stamp on the last page
        // ------------------------------------------------------------
        using (Document doc = new Document(mergedPdf))
        {
            // Determine the last page (Aspose.Pdf uses 1‑based indexing)
            int lastPageNumber = doc.Pages.Count;

            // Create a text stamp
            TextStamp stamp = new TextStamp("Confidential")
            {
                // Position the stamp at the bottom‑center of the page
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Bottom
            };

            // Customize appearance via the read‑only TextState object
            stamp.TextState.FontSize = 14;
            stamp.TextState.FontStyle = FontStyles.Bold;
            stamp.TextState.Font = FontRepository.FindFont("Arial");

            // Add the stamp to the last page
            doc.Pages[lastPageNumber].AddStamp(stamp);

            // Save the final PDF
            doc.Save(finalPdf);
        }

        Console.WriteLine($"PDF concatenated and stamped successfully: {finalPdf}");
    }
}
