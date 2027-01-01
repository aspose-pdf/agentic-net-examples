// Concatenate PDFs and Apply Text Stamp
//
// Demonstrates how to merge multiple PDF files using PdfFileEditor and then add a semi‑transparent
// text stamp to the first page of the merged document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text; // for TextState

class Program
{
    static void Main()
    {
        // Input PDF files to concatenate
        string[] pdfFiles = { "doc1.pdf", "doc2.pdf", "doc3.pdf" };
        // Path for the intermediate concatenated PDF
        const string concatenatedPath = "merged.pdf";
        // Final output PDF with the text stamp applied
        const string finalOutputPath = "final_output.pdf";

        // Verify that all source files exist
        foreach (string file in pdfFiles)
        {
            if (!File.Exists(file))
            {
                Console.Error.WriteLine($"Source file not found: {file}");
                return;
            }
        }

        // -------------------------------------------------
        // 1. Concatenate PDFs using PdfFileEditor (no using needed)
        // -------------------------------------------------
        PdfFileEditor editor = new PdfFileEditor();
        // Concatenate accepts an array of file paths and the destination path
        editor.Concatenate(pdfFiles, concatenatedPath);

        // -------------------------------------------------
        // 2. Load the concatenated PDF, add a text stamp on page 1, and save
        // -------------------------------------------------
        using (Document doc = new Document(concatenatedPath))
        {
            // Create a text stamp
            TextStamp stamp = new TextStamp("Confidential")
            {
                // Position the stamp at the top‑right corner of the page
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment   = VerticalAlignment.Top,
                // Make the stamp semi‑transparent
                Opacity = 0.5,
                // Enable background for the stamp
                Background = true
            };

            // Set background colour via the TextState (BackgroundColor property exists on TextState)
            stamp.TextState.BackgroundColor = Aspose.Pdf.Color.Yellow;

            // Add the stamp to the first page (pages are 1‑based)
            doc.Pages[1].AddStamp(stamp);

            // Save the final PDF
            doc.Save(finalOutputPath);
        }

        Console.WriteLine($"PDFs concatenated and stamped successfully: {finalOutputPath}");
    }
}
