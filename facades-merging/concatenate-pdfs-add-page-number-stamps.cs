// Concatenate PDFs and Add Page Number Stamps
//
// Demonstrates how to merge two PDF files using PdfFileEditor, then iterate through the combined
// document to stamp each page with its page number, and finally save the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF files to concatenate
        const string firstPdf  = "first.pdf";
        const string secondPdf = "second.pdf";

        // Intermediate file after concatenation
        const string concatenatedPdf = "concatenated.pdf";

        // Final output file with page-number stamps
        const string outputPdf = "final_stamped.pdf";

        // Verify input files exist
        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both input PDF files are missing.");
            return;
        }

        try
        {
            // ---------- Concatenate PDFs using PdfFileEditor ----------
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap in using.
            PdfFileEditor editor = new PdfFileEditor();
            editor.Concatenate(firstPdf, secondPdf, concatenatedPdf);
            // -----------------------------------------------------------

            // ---------- Add page-number stamp to each page ----------
            // Load the concatenated PDF for further processing.
            using (Document doc = new Document(concatenatedPdf))
            {
                // Iterate pages (1‑based indexing)
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    // Create a TextStamp showing the current page number
                    TextStamp pageNumberStamp = new TextStamp($"Page {i}")
                    {
                        // Position the stamp at the bottom‑center of the page
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment   = VerticalAlignment.Bottom,
                        // Optional: adjust margin from the bottom edge
                        BottomMargin = 10
                    };

                    // Add the stamp to the current page
                    doc.Pages[i].AddStamp(pageNumberStamp);
                }

                // Save the final PDF with stamps
                doc.Save(outputPdf);
            }
            // -------------------------------------------------------

            Console.WriteLine($"Successfully created stamped PDF: '{outputPdf}'");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            // Clean up the intermediate file if desired
            if (File.Exists(concatenatedPdf))
            {
                try { File.Delete(concatenatedPdf); } catch { /* ignore cleanup errors */ }
            }
        }
    }
}