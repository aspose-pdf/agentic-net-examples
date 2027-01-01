// Merge PDFs and Apply a Text Stamp
//
// The example concatenates two PDF files using PdfFileEditor, then loads the merged document, adds
// a centered semi‑transparent text stamp to the first page, and saves the final PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text; // needed for TextState, FontStyles, Color

class Program
{
    static void Main()
    {
        // Input PDF files to concatenate
        const string firstPdf  = "first.pdf";
        const string secondPdf = "second.pdf";

        // Temporary merged file and final output file
        const string mergedPdf = "merged.pdf";
        const string finalPdf  = "final.pdf";

        // Verify source files exist
        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both source PDF files are missing.");
            return;
        }

        // Concatenate PDFs using PdfFileEditor (no using – not IDisposable)
        PdfFileEditor editor = new PdfFileEditor();
        editor.Concatenate(firstPdf, secondPdf, mergedPdf);

        // Load the merged PDF, add a text stamp to the first page, and save
        using (Document doc = new Document(mergedPdf))
        {
            // Create a text stamp with custom content
            TextStamp stamp = new TextStamp("Custom Text")
            {
                // Position the stamp in the center of the page
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Center,
                // Optional styling
                Background = true,
                Opacity    = 0.5
            };

            // Configure the stamp's text appearance via the read‑only TextState object
            stamp.TextState.FontSize   = 24;
            stamp.TextState.FontStyle  = FontStyles.Bold;
            stamp.TextState.ForegroundColor = Color.FromRgb(0, 0, 1); // Blue

            // Add the stamp only to the first page (pages are 1‑based)
            doc.Pages[1].AddStamp(stamp);

            // Save the final PDF
            doc.Save(finalPdf);
        }

        Console.WriteLine($"Concatenated PDF saved as '{mergedPdf}'.");
        Console.WriteLine($"Final PDF with stamp saved as '{finalPdf}'.");
    }
}
