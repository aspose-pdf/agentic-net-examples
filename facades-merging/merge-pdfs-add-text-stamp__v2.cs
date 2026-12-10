// Merge PDFs and Apply a Text Stamp
//
// Demonstrates how to concatenate multiple PDF files using PdfFileEditor, add a red "Confidential"
// text stamp to the first page, and save the resulting document.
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
        // Input PDF files to concatenate
        string[] sourceFiles = { "doc1.pdf", "doc2.pdf", "doc3.pdf" };
        // Path for the intermediate merged PDF
        string mergedPath = "merged.pdf";
        // Final output PDF with the text stamp
        string outputPath = "final_output.pdf";

        // Verify that all source files exist
        foreach (string file in sourceFiles)
        {
            if (!File.Exists(file))
            {
                Console.Error.WriteLine($"Source file not found: {file}");
                return;
            }
        }

        // Concatenate PDFs using PdfFileEditor (does NOT implement IDisposable)
        PdfFileEditor editor = new PdfFileEditor();
        editor.Concatenate(sourceFiles, mergedPath);

        // Add a text stamp on the first page of the merged PDF
        using (Document doc = new Document(mergedPath))
        {
            // Create a text stamp
            TextStamp stamp = new TextStamp("Confidential")
            {
                // Position the stamp (coordinates are in points; origin is bottom-left)
                // Here we place it near the top-left corner
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment   = VerticalAlignment.Top,
                // Optional offset from the alignment point
                XIndent = 20,
                YIndent = 20
            };

            // Configure text appearance
            stamp.TextState.FontSize = 24;
            stamp.TextState.ForegroundColor = Aspose.Pdf.Color.Red;
            stamp.TextState.FontStyle = FontStyles.Bold;

            // Apply the stamp to the first page (pages are 1‑based)
            doc.Pages[1].AddStamp(stamp);

            // Save the final PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDFs concatenated and stamped successfully: {outputPath}");
    }
}