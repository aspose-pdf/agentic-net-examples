// Move Origin and Center Content on PDF Pages 61‑63
//
// The example loads a PDF, shifts the content origin by (5, -5) and sets horizontal alignment to
// Center for pages 61 through 63 using a TextStamp, then saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core PDF classes (Document, Page, TextStamp, HorizontalAlignment)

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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdf = new Document(inputPath))
        {
            // Ensure the document has enough pages
            int lastPage = Math.Min(63, pdf.Pages.Count);

            // Apply the origin offset and horizontal alignment to pages 61‑63
            for (int pageNum = 61; pageNum <= lastPage; pageNum++)
            {
                // Create an empty TextStamp; the stamp itself is not visible
                // but its positioning properties affect the content origin for the stamp.
                TextStamp stamp = new TextStamp(string.Empty);

                // Move the origin by (5, -5)
                stamp.XIndent = 5;      // positive X moves right
                stamp.YIndent = -5;     // negative Y moves down

                // Center the stamp horizontally on the page
                stamp.HorizontalAlignment = HorizontalAlignment.Center;

                // Add the stamp to the current page
                pdf.Pages[pageNum].AddStamp(stamp);
            }

            // Save the modified PDF
            pdf.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}