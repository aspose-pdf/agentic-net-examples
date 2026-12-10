// Shift Page Origin and Apply Zoom Using PdfPageEditor
//
// Loads a PDF, applies a 1.7 zoom factor to page 5, shifts its origin by setting left and bottom
// margins, and saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF with PdfPageEditor
        PdfPageEditor editor = new PdfPageEditor();
        editor.BindPdf(inputPath);

        // Apply zoom factor 1.7 to page 5 (Zoom property expects a float)
        editor.ProcessPages = new int[] { 5 };          // 1‑based page numbers
        editor.Zoom = 1.7f;                              // float literal

        // Save to a temporary file after zoom is applied
        string tempPath = Path.Combine(Path.GetDirectoryName(outputPath) ?? "", "temp_zoom.pdf");
        editor.Save(tempPath);

        // Shift the origin of page 5 by adjusting its margins
        using (Document doc = new Document(tempPath))
        {
            if (doc.Pages.Count >= 5)
            {
                // Set left margin to 60 and bottom margin to 10 (units are points)
                Aspose.Pdf.MarginInfo margin = new Aspose.Pdf.MarginInfo(60, 0, 0, 10);
                doc.Pages[5].PageInfo.Margin = margin;
            }

            // Save the final updated PDF
            doc.Save(outputPath);
        }

        // Remove the temporary file
        try { File.Delete(tempPath); } catch { }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
