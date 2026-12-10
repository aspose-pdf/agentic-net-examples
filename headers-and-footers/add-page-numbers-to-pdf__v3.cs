// Add Page Numbers to PDF Using PageNumberStamp
//
// Demonstrates loading a PDF, creating a PageNumberStamp with a custom "Page {0} of {1}" format,
// applying it to every page, and saving the updated document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Create a PageNumberStamp with the required format
            PageNumberStamp pageNumberStamp = new PageNumberStamp
            {
                Format = "Page {0} of {1}",
                BottomMargin = 20,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom
            };

            // TextState is a read‑only property – modify the returned instance instead of assigning a new one
            pageNumberStamp.TextState.FontSize = 12;
            pageNumberStamp.TextState.FontStyle = FontStyles.Bold;
            pageNumberStamp.TextState.ForegroundColor = Color.FromRgb(0, 0, 0); // black

            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                doc.Pages[i].AddStamp(pageNumberStamp);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with page numbers saved to '{outputPath}'.");
    }
}
