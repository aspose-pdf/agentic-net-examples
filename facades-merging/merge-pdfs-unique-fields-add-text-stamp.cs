// Merge PDFs with Unique Form Fields and Add Text Stamp
//
// The example merges two PDF files while keeping form field names unique, then adds a red
// "Confidential" text stamp to the last page of the merged document and saves the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Input PDF files
        const string firstPdf  = "first.pdf";
        const string secondPdf = "second.pdf";

        // Temporary file for the concatenated result
        const string combinedTemp = "combined_temp.pdf";

        // Final output file after adding the stamp
        const string finalPdf = "final.pdf";

        // Verify that both source files exist
        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // ------------------------------------------------------------
        // Concatenate PDFs using PdfFileEditor and keep form fields unique
        // ------------------------------------------------------------
        PdfFileEditor editor = new PdfFileEditor();
        editor.KeepFieldsUnique = true; // Ensure form field names remain unique after merge
        editor.Concatenate(new[] { firstPdf, secondPdf }, combinedTemp);

        // ------------------------------------------------------------
        // Load the concatenated PDF, add a text stamp on the last page, and save
        // ------------------------------------------------------------
        using (Document doc = new Document(combinedTemp))
        {
            // Create a text stamp
            TextStamp stamp = new TextStamp("Confidential");
            stamp.HorizontalAlignment = HorizontalAlignment.Center;
            stamp.VerticalAlignment   = VerticalAlignment.Bottom;
            // Use YIndent instead of the non‑existent Margin property (20 points from bottom)
            stamp.YIndent = 20;

            // Configure the visual appearance via the read‑only TextState object
            stamp.TextState.FontSize       = 24;
            stamp.TextState.FontStyle      = FontStyles.Bold;
            stamp.TextState.ForegroundColor = Aspose.Pdf.Color.Red;

            // Get the last page (Aspose.Pdf uses 1‑based indexing)
            Page lastPage = doc.Pages[doc.Pages.Count];
            lastPage.AddStamp(stamp);

            // Save the final PDF
            doc.Save(finalPdf);
        }

        // Clean up the temporary combined file
        try { File.Delete(combinedTemp); } catch { }

        Console.WriteLine($"PDF concatenated and stamped successfully: {finalPdf}");
    }
}
