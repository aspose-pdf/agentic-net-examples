// Merge PDFs and Add a Text Stamp to the Second Page
//
// Demonstrates how to concatenate two PDF files using PdfFileEditor, then load the merged document,
// place a red "Confidential" text stamp on page two, and save the final PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text; // For FontStyles, TextState, Color

class Program
{
    static void Main()
    {
        // Input PDF files to concatenate
        const string firstPdf  = "first.pdf";
        const string secondPdf = "second.pdf";
        // Temporary file that will hold the concatenated result
        const string mergedPdf = "merged.pdf";
        // Final output file after adding the stamp
        const string finalPdf  = "final.pdf";

        // Verify source files exist
        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both source PDF files are missing.");
            return;
        }

        // ------------------------------------------------------------
        // 1. Concatenate the two PDFs using PdfFileEditor (Facades API)
        // ------------------------------------------------------------
        PdfFileEditor editor = new PdfFileEditor();
        // Concatenate firstPdf + secondPdf into mergedPdf
        editor.Concatenate(firstPdf, secondPdf, mergedPdf);

        // ------------------------------------------------------------
        // 2. Load the concatenated PDF, add a text stamp on the second page
        // ------------------------------------------------------------
        if (!File.Exists(mergedPdf))
        {
            Console.Error.WriteLine($"Concatenation failed, file not found: {mergedPdf}");
            return;
        }

        using (Document doc = new Document(mergedPdf))
        {
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The merged document does not contain a second page.");
                return;
            }

            // Create a text stamp
            TextStamp stamp = new TextStamp("Confidential")
            {
                // Position the stamp (coordinates are in points; origin is bottom‑left)
                XIndent = 100,
                YIndent = 500
            };

            // Configure the stamp's appearance via its read‑only TextState object
            stamp.TextState.FontSize = 24;
            stamp.TextState.FontStyle = FontStyles.Bold;
            stamp.TextState.ForegroundColor = Color.Red;

            // Add the stamp to the second page (pages are 1‑based)
            Page secondPage = doc.Pages[2];
            secondPage.AddStamp(stamp);

            // Save the final PDF
            doc.Save(finalPdf);
        }

        Console.WriteLine($"Successfully created '{finalPdf}' with a text stamp on page 2.");
    }
}
