// Merge PDFs and Add Source File Stamp
//
// Shows how to merge two PDF documents with Aspose.Pdf, place a text stamp on the first page that
// displays the source file names, and save the combined PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Input PDF file paths
        const string firstPdfPath  = "first.pdf";
        const string secondPdfPath = "second.pdf";
        // Output merged PDF path
        const string outputPdfPath = "merged.pdf";

        // Verify input files exist
        if (!File.Exists(firstPdfPath))
        {
            Console.Error.WriteLine($"File not found: {firstPdfPath}");
            return;
        }
        if (!File.Exists(secondPdfPath))
        {
            Console.Error.WriteLine($"File not found: {secondPdfPath}");
            return;
        }

        // Merge PDFs using nested using blocks (document-disposal-with-using rule)
        using (Document target = new Document(firstPdfPath))
        using (Document source = new Document(secondPdfPath))
        {
            // Append all pages from the source document to the target document
            target.Pages.Add(source.Pages);

            // Create a text stamp that shows the names of the source files
            string stampText = $"{Path.GetFileName(firstPdfPath)} + {Path.GetFileName(secondPdfPath)}";
            TextStamp textStamp = new TextStamp(stampText)
            {
                // Position the stamp at the top‑right corner of the page
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment   = VerticalAlignment.Top,
                // Slight offset from the edges
                XIndent = 10,
                YIndent = 10,
                // Appearance settings
                Background = true,
                Opacity = 0.5
            };

            // Configure TextState (read‑only property – modify the returned instance)
            textStamp.TextState.BackgroundColor = Color.LightGray;
            textStamp.TextState.FontSize = 12;
            textStamp.TextState.FontStyle = FontStyles.Bold;
            textStamp.TextState.ForegroundColor = Color.Black;

            // Add the stamp only to the first page (pages are 1‑based)
            target.Pages[1].AddStamp(textStamp);

            // Save the merged PDF (save inside using block so target stays alive)
            target.Save(outputPdfPath);
        }

        Console.WriteLine($"Merged PDF saved to '{outputPdfPath}'.");
    }
}
