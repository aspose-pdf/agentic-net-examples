// Add Header and Custom Page Numbers to PDF
//
// Loads an existing PDF, inserts a styled header on each page, and adds a custom formatted
// page‑number stamp at the bottom before saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string headerText = "Document Header";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a PageNumberStamp with a custom format
            PageNumberStamp pageNumberStamp = new PageNumberStamp();
            pageNumberStamp.Format = "Page {0} of {1}"; // {0}=current, {1}=total
            pageNumberStamp.HorizontalAlignment = HorizontalAlignment.Center;
            pageNumberStamp.VerticalAlignment = VerticalAlignment.Bottom;
            pageNumberStamp.Background = false;
            // Styling – modify the existing TextState instance (read‑only property)
            pageNumberStamp.TextState.FontSize = 12;
            pageNumberStamp.TextState.FontStyle = FontStyles.Bold;
            pageNumberStamp.TextState.Font = FontRepository.FindFont("Arial");
            pageNumberStamp.TextState.ForegroundColor = Aspose.Pdf.Color.DarkGray;

            // Iterate pages using 1‑based indexing (Aspose.Pdf rule)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Add the header text as a TextFragment at the top of the page
                TextFragment header = new TextFragment(headerText);
                header.Position = new Position(50, page.PageInfo.Height - 50);
                // Styling – modify the existing TextState instance
                header.TextState.FontSize = 14;
                header.TextState.FontStyle = FontStyles.Bold;
                header.TextState.Font = FontRepository.FindFont("Arial");
                header.TextState.ForegroundColor = Aspose.Pdf.Color.Blue;

                // Add the header fragment to the page's paragraphs collection
                page.Paragraphs.Add(header);

                // Apply the page number stamp to the current page
                page.AddStamp(pageNumberStamp);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with header and page numbers to '{outputPath}'.");
    }
}
