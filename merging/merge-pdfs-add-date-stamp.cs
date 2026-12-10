// Merge PDFs and Add Date Stamp
//
// Shows how to merge two PDF documents using Document.Pages.Add, apply a formatted text stamp with
// the current merge date to each page, and save the combined PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string firstPdf = "first.pdf";
        const string secondPdf = "second.pdf";
        const string outputPdf = "merged_with_stamp.pdf";

        // Verify input files exist
        if (!File.Exists(firstPdf))
        {
            Console.Error.WriteLine($"File not found: {firstPdf}");
            return;
        }
        if (!File.Exists(secondPdf))
        {
            Console.Error.WriteLine($"File not found: {secondPdf}");
            return;
        }

        // Merge PDFs inside nested using blocks (lifecycle rule)
        using (Document target = new Document(firstPdf))
        using (Document source = new Document(secondPdf))
        {
            // Append all pages from source to target
            target.Pages.Add(source.Pages);

            // Create a formatted text stamp with the merge date
            string mergeDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            TextStamp stamp = new TextStamp($"Merged on {mergeDate}")
            {
                // Position the stamp at the bottom‑right corner
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment   = VerticalAlignment.Bottom,
                // Use margin‑style properties that actually exist
                RightMargin = 10,
                BottomMargin = 10
            };

            // Define text appearance (TextState is read‑only, so set its members after construction)
            stamp.TextState.FontSize = 12;
            stamp.TextState.FontStyle = FontStyles.Bold;
            stamp.TextState.ForegroundColor = Color.FromRgb(0.2, 0.2, 0.8); // dark blue

            // Apply the stamp to every page (per‑page stamp rule)
            foreach (Page page in target.Pages)
            {
                page.AddStamp(stamp);
            }

            // Save the merged PDF with the stamp
            target.Save(outputPdf);
        }

        Console.WriteLine($"Merged PDF saved to '{outputPdf}'.");
    }
}
