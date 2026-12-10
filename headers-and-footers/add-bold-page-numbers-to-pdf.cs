// Add Bold Page Numbers to PDF
//
// Demonstrates loading a PDF, creating a PageNumberStamp with bold font style, applying it to every
// page, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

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

        using (Document doc = new Document(inputPath))
        {
            // Create a page number stamp
            PageNumberStamp pageNumberStamp = new PageNumberStamp();

            // Set the font style to bold
            pageNumberStamp.TextState.FontStyle = FontStyles.Bold;

            // Optional positioning settings
            pageNumberStamp.HorizontalAlignment = HorizontalAlignment.Right;
            pageNumberStamp.VerticalAlignment   = VerticalAlignment.Bottom;
            pageNumberStamp.BottomMargin        = 10;
            pageNumberStamp.RightMargin         = 10;

            // Apply the stamp to every page
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                doc.Pages[i].AddStamp(pageNumberStamp);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with page numbers to '{outputPath}'.");
    }
}