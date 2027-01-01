// Concatenate PDFs and Add Text Stamp to Second Page
//
// Shows how to merge two PDF files using PdfFileEditor, then load the merged document and place a
// red "Confidential" text stamp on the second page with Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text; // needed for TextState, FontStyles, FontRepository

class Program
{
    static void Main()
    {
        // Input PDF files to concatenate
        const string firstPdf  = "first.pdf";
        const string secondPdf = "second.pdf";

        // Path for the intermediate concatenated PDF
        const string mergedPdf = "merged.pdf";

        // Final output PDF after adding the text stamp
        const string finalPdf = "final.pdf";

        // Verify source files exist
        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both source PDF files are missing.");
            return;
        }

        // -------------------------------------------------
        // 1. Concatenate the two PDFs using PdfFileEditor
        // -------------------------------------------------
        var editor = new PdfFileEditor();
        // Concatenate firstPdf + secondPdf -> mergedPdf
        editor.Concatenate(firstPdf, secondPdf, mergedPdf);

        // -------------------------------------------------
        // 2. Load the concatenated PDF and add a text stamp
        // -------------------------------------------------
        using (Document doc = new Document(mergedPdf))
        {
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The merged PDF does not contain a second page.");
                return;
            }

            // Prepare the TextState (font, size, style, colour)
            var textState = new TextState
            {
                Font = FontRepository.FindFont("Arial"),
                FontSize = 24,
                FontStyle = FontStyles.Bold,
                ForegroundColor = Color.Red
            };

            // Create a text stamp using the constructor that accepts TextState
            var textStamp = new TextStamp("Confidential", textState)
            {
                // Position the stamp near the top‑right corner of the page
                XIndent = 400, // horizontal offset from the left
                YIndent = 750, // vertical offset from the bottom
                // Make the stamp appear on top of existing content (default is false)
                Background = false // <-- corrected property name
            };

            // Add the stamp to the second page (pages are 1‑based)
            Page secondPage = doc.Pages[2];
            secondPage.AddStamp(textStamp);

            // Save the final PDF
            doc.Save(finalPdf);
        }

        Console.WriteLine($"PDFs concatenated and stamped successfully. Output: {finalPdf}");
    }
}
