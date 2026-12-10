// Extract ArtBox Dimensions of a PDF Page and Save to CSV
//
// Shows how to open a PDF with PdfPageEditor, retrieve the ArtBox rectangle of page 4, and write
// its coordinates and size to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "artbox_page4.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // PdfPageEditor implements IDisposable, so wrap it in a using block.
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Bind the PDF document to the editor.
            editor.BindPdf(inputPdfPath);

            // Ensure the requested page exists (pages are 1‑based).
            int totalPages = editor.GetPages();
            int pageNumber = Math.Min(4, totalPages);

            // Get the ArtBox rectangle of the page. The box name is a string: "art".
            // The method returns a System.Drawing.Rectangle (X, Y, Width, Height).
            Rectangle artBox = editor.GetPageBoxSize(pageNumber, "art");

            // Calculate coordinates and size.
            double llx = artBox.X;
            double lly = artBox.Y;
            double urx = artBox.X + artBox.Width;
            double ury = artBox.Y + artBox.Height;
            double width = artBox.Width;
            double height = artBox.Height;

            // Write results to CSV.
            // CSV format: PageNumber,BoxType,LLX,LLY,URX,URY,Width,Height
            string header = "PageNumber,BoxType,LLX,LLY,URX,URY,Width,Height";
            string csvLine = $"{pageNumber},ArtBox,{llx},{lly},{urx},{ury},{width},{height}";
            try
            {
                File.WriteAllText(outputCsvPath, header + Environment.NewLine + csvLine);
                Console.WriteLine($"ArtBox dimensions written to '{outputCsvPath}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error writing CSV: {ex.Message}");
            }
        }
    }
}
