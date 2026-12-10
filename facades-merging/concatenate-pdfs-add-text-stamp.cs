// Concatenate PDFs and Add Text Stamp
//
// Demonstrates how to merge two PDF files using PdfFileEditor, then place a custom text stamp on
// the first page and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdf1 = "first.pdf";
        const string pdf2 = "second.pdf";
        const string concatenatedPath = "concatenated.pdf";
        const string finalPath = "final.pdf";
        const string stampText = "Confidential";

        // Verify that both source PDFs exist
        if (!File.Exists(pdf1) || !File.Exists(pdf2))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Concatenate the two PDFs using PdfFileEditor (does NOT implement IDisposable)
        PdfFileEditor editor = new PdfFileEditor();
        editor.Concatenate(pdf1, pdf2, concatenatedPath);

        // Open the concatenated PDF, add a text stamp to the first page, and save the result
        using (Document doc = new Document(concatenatedPath))
        {
            // Create a text stamp with custom content
            TextStamp textStamp = new TextStamp(stampText)
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Top,
                Background          = false,
                Opacity             = 0.5
            };
            // Configure text appearance
            textStamp.TextState.FontSize = 24;
            textStamp.TextState.FontStyle = Aspose.Pdf.Text.FontStyles.Bold;
            textStamp.TextState.ForegroundColor = Aspose.Pdf.Color.Red;

            // Pages are 1‑based; add the stamp to the first page
            doc.Pages[1].AddStamp(textStamp);

            // Save the final PDF
            doc.Save(finalPath);
        }

        Console.WriteLine($"PDFs concatenated and stamped. Output saved to '{finalPath}'.");
    }
}