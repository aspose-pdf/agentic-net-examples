// Concatenate PDFs and Add Page Number Stamps
//
// Shows how to merge two PDF files using PdfFileEditor and then stamp each page with its page
// number using TextStamp.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text; // for TextState, FontStyles

class Program
{
    static void Main()
    {
        const string pdf1 = "first.pdf";
        const string pdf2 = "second.pdf";
        const string mergedPath = "merged.pdf";
        const string finalPath = "final.pdf";

        // Ensure both source PDFs exist
        if (!File.Exists(pdf1) || !File.Exists(pdf2))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Concatenate the two PDFs using PdfFileEditor (it does NOT implement IDisposable)
        PdfFileEditor editor = new PdfFileEditor();
        editor.Concatenate(pdf1, pdf2, mergedPath);

        // Open the concatenated document for further processing
        using (Document doc = new Document(mergedPath))
        {
            // Add a page‑number stamp to each page
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                // Create a text stamp containing the page number
                TextStamp pageNumberStamp = new TextStamp(i.ToString())
                {
                    // Position the stamp at the bottom‑right corner using margin properties
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment   = VerticalAlignment.Bottom,
                    RightMargin = 10,
                    BottomMargin = 10,

                    // Visual appearance
                    Background = false,
                    Opacity    = 0.5
                };

                // TextState is read‑only – modify the existing instance instead of assigning a new one
                pageNumberStamp.TextState.FontSize = 12;
                pageNumberStamp.TextState.FontStyle = FontStyles.Bold;
                pageNumberStamp.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

                // Apply the stamp to the current page
                doc.Pages[i].AddStamp(pageNumberStamp);
            }

            // Save the final PDF with page numbers
            doc.Save(finalPath);
        }

        Console.WriteLine($"Concatenated PDF with page numbers saved to '{finalPath}'.");
    }
}
