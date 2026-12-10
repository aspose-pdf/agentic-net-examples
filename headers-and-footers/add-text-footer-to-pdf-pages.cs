// Add Text Footer to PDF Pages
//
// Loads a PDF, iterates over each page, creates a styled TextFragment positioned as a centered
// footer, and saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string footerText = "Confidential - Footer";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // NOTE: BatesNumbering is part of the Aspose.Pdf.Facades namespace, which is prohibited by the hard rule.
            // Therefore we omit explicit removal of Bates numbering. If removal is required, it must be performed
            // via core APIs (e.g., searching and deleting matching text fragments) which is beyond the scope of this
            // simple example.

            // Add a footer text to each page
            foreach (Page page in doc.Pages)
            {
                // Create a text fragment for the footer
                TextFragment footer = new TextFragment(footerText);
                // Set visual appearance
                footer.TextState.FontSize = 10;
                footer.TextState.Font = FontRepository.FindFont("Arial");
                footer.TextState.ForegroundColor = Aspose.Pdf.Color.Gray;
                // Center the footer horizontally, place it near the bottom
                double pageWidth  = page.PageInfo.Width;
                double xCenter    = pageWidth / 2;
                double yPosition  = 20; // 20 units from the bottom edge
                footer.Position = new Position(xCenter, yPosition);
                footer.HorizontalAlignment = HorizontalAlignment.Center;

                // Append the footer to the page's paragraph collection
                page.Paragraphs.Add(footer);
            }

            // Save the updated PDF (PDF is the default format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
