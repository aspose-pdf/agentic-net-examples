// Add Table of Contents Page to PDF
//
// Demonstrates inserting a blank page at the beginning of a PDF, configuring TocInfo for a Table of
// Contents, optionally adding headings, and saving the updated document.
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
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Insert a new blank page at the beginning of the document.
            Page tocPage = doc.Pages.Insert(1);

            // Configure the Table of Contents information.
            TocInfo toc = new TocInfo
            {
                Title = new TextFragment("Table of Contents"), // Title must be a TextFragment
                IsShowPageNumbers = true,
                LineDash = TabLeaderType.Solid,
                PageNumbersPrefix = "p. "
                // Additional properties (e.g., FormatArray) can be set here if needed.
            };

            // Assign the TocInfo to the inserted page.
            tocPage.TocInfo = toc;

            // OPTIONAL: add headings that will become TOC entries.
            // A Heading with IsInList = true and TocPage set will be listed.
            if (doc.Pages.Count > 1)
            {
                var heading = new Heading(1)
                {
                    Text = "First Section",
                    IsInList = true,
                    TocPage = tocPage,
                    DestinationPage = doc.Pages[2],
                    Top = 100
                };
                tocPage.Paragraphs.Add(heading);
            }

            // Save the modified document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with Table of Contents at '{outputPath}'.");
    }
}
