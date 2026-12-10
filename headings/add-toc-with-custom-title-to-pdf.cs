// Add Table of Contents with Custom Title to PDF
//
// Loads an existing PDF, inserts a new first page, configures a TocInfo object with a custom title
// and formatting, and saves the document with an automatically generated table of contents.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_with_toc.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF
        using (Document doc = new Document(inputPath))
        {
            // Insert a new page at the beginning – this page will become the TOC page
            Page tocPage = doc.Pages.Insert(1);

            // Create the title for the TOC
            TextFragment title = new TextFragment("Report Contents");
            title.TextState.FontSize = 20;
            title.TextState.FontStyle = FontStyles.Bold;

            // Configure the TOC information
            TocInfo tocInfo = new TocInfo
            {
                Title = title,                 // Title expects a TextFragment
                IsShowPageNumbers = true,      // optional – show page numbers in the TOC
                LineDash = TabLeaderType.Dash // optional styling for the leader dots
            };

            // Assign the TOC info to the inserted page
            tocPage.TocInfo = tocInfo;

            // The actual TOC entries are generated automatically on Save for any
            // Heading objects in the document that have IsInList = true.
            // (If the source PDF already contains such headings, they will appear in the TOC.)

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with Table of Contents saved to '{outputPath}'.");
    }
}
