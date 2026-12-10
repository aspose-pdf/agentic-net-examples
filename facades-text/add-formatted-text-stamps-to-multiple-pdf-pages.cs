// Add Formatted Text Stamps to Multiple PDF Pages
//
// Shows how to bind a PDF with PdfFileMend, place several formatted TextStamp objects on different
// pages at specific coordinates, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF using the Facades API (PdfFileMend)
        PdfFileMend pdfMend = new PdfFileMend();
        pdfMend.BindPdf(inputPath);

        // Load the same document with the core API to add stamps
        using (Document doc = new Document(inputPath))
        {
            // ----- Page 1: Large bold header at top‑left -----
            TextStamp headerStamp = new TextStamp("Document Header");
            headerStamp.TextState.Font = FontRepository.FindFont("Arial");
            headerStamp.TextState.FontSize = 24F;
            headerStamp.TextState.FontStyle = FontStyles.Bold;
            headerStamp.HorizontalAlignment = HorizontalAlignment.Left;
            headerStamp.VerticalAlignment   = VerticalAlignment.Top;
            headerStamp.XIndent = 50;   // distance from left edge
            headerStamp.YIndent = 50;   // distance from top edge
            doc.Pages[1].AddStamp(headerStamp);   // Pages are 1‑based

            // ----- Page 2: Italic note centered at bottom -----
            TextStamp noteStamp = new TextStamp("Second page note");
            noteStamp.TextState.Font = FontRepository.FindFont("Times New Roman");
            noteStamp.TextState.FontSize = 14F;
            noteStamp.TextState.FontStyle = FontStyles.Italic;
            noteStamp.TextState.ForegroundColor = Color.FromRgb(0.2, 0.5, 0.8);
            noteStamp.HorizontalAlignment = HorizontalAlignment.Center;
            noteStamp.VerticalAlignment   = VerticalAlignment.Bottom;
            noteStamp.XIndent = 0;      // centered, no horizontal offset
            noteStamp.YIndent = 30;     // distance from bottom edge
            doc.Pages[2].AddStamp(noteStamp);

            // ----- Page 3: Two lines with different styles -----
            // Line 1
            TextStamp line1 = new TextStamp("First line on page 3");
            line1.TextState.Font = FontRepository.FindFont("Calibri");
            line1.TextState.FontSize = 16F;
            line1.TextState.FontStyle = FontStyles.Bold;
            line1.HorizontalAlignment = HorizontalAlignment.Right;
            line1.VerticalAlignment   = VerticalAlignment.Top;
            line1.XIndent = 40;
            line1.YIndent = 100;
            doc.Pages[3].AddStamp(line1);

            // Line 2 (different color and size)
            TextStamp line2 = new TextStamp("Second line on page 3");
            line2.TextState.Font = FontRepository.FindFont("Calibri");
            line2.TextState.FontSize = 12F;
            line2.TextState.FontStyle = FontStyles.Regular;
            line2.TextState.ForegroundColor = Color.FromRgb(0.8, 0.1, 0.1);
            line2.HorizontalAlignment = HorizontalAlignment.Right;
            line2.VerticalAlignment   = VerticalAlignment.Top;
            line2.XIndent = 40;
            line2.YIndent = 130;   // lower than the first line
            doc.Pages[3].AddStamp(line2);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with formatted text stamps saved to '{outputPath}'.");
    }
}
