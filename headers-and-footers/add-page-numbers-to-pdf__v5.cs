// Add Page Numbers to PDF Using PageNumberStamp
//
// Shows how to load a PDF, create a PageNumberStamp, set its TextState to Times New Roman, apply
// the stamp to every page, and save the updated document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a page number stamp
            PageNumberStamp pageNumberStamp = new PageNumberStamp
            {
                // Optional: set position and appearance
                BottomMargin = 20,
                RightMargin  = 20
            };

            // Configure the text appearance – TextState is read‑only, so modify the existing instance
            pageNumberStamp.TextState.Font = FontRepository.FindFont("Times New Roman");
            pageNumberStamp.TextState.FontSize = 12;
            pageNumberStamp.TextState.ForegroundColor = Color.Black;

            // Add the stamp to every page
            foreach (Page page in doc.Pages)
            {
                page.AddStamp(pageNumberStamp);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Page numbers added and saved to '{outputPath}'.");
    }
}
