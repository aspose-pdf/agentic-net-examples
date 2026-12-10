// Add Multi‑Line Watermark to PDF and Generate Report
//
// Demonstrates loading a PDF with Aspose.Pdf, applying a multi‑line text stamp as a
// semi‑transparent watermark on each page, and creating a text report that lists each watermark
// line per page.
//
// Aspose.PDF for .NET 26.11.0 example (Facades watermarks), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Paths
        const string inputPdf  = "input.pdf";
        const string outputPdf = "watermarked.pdf";
        const string reportTxt = "watermark_report.txt";

        // Verify input file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Define multi‑line watermark text
        string[] watermarkLines = new[]
        {
            "Confidential",
            "Do Not Distribute",
            "© 2026 Company"
        };
        // Combine lines with newline characters – TextStamp supports '\n'
        string watermarkText = string.Join("\n", watermarkLines);

        // StringBuilder for the report
        StringBuilder reportBuilder = new StringBuilder();

        // Load PDF with Document (no PdfFileStamp facade) and apply watermark to each page
        using (Document doc = new Document(inputPdf))
        {
            int pageNumber = 1;
            foreach (Page page in doc.Pages)
            {
                // Create a TextStamp with the multi‑line text
                TextStamp stamp = new TextStamp(watermarkText)
                {
                    // Positioning – center of the page
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment   = VerticalAlignment.Center,
                    // Make the stamp semi‑transparent
                    Opacity = 0.3,
                    // Rotate for typical watermark appearance
                    RotateAngle = 45
                };

                // Text appearance
                stamp.TextState.FontSize = 48;
                stamp.TextState.FontStyle = FontStyles.Bold;
                stamp.TextState.ForegroundColor = Color.Gray;

                // Add the stamp to the current page
                page.AddStamp(stamp);

                // Record the watermark lines for this page in the report
                for (int lineIdx = 0; lineIdx < watermarkLines.Length; lineIdx++)
                {
                    reportBuilder.AppendLine($"Page {pageNumber} - Line {lineIdx + 1}: {watermarkLines[lineIdx]}");
                }

                pageNumber++;
            }

            // Save the watermarked PDF
            doc.Save(outputPdf);
        }

        // Write the report to a text file
        File.WriteAllText(reportTxt, reportBuilder.ToString());

        Console.WriteLine($"Watermarked PDF saved to '{outputPdf}'.");
        Console.WriteLine($"Report generated at '{reportTxt}'.");
    }
}
