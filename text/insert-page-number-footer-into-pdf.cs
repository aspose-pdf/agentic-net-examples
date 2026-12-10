// Insert Page Number Footer into PDF
//
// Demonstrates how to load a PDF, create a footer with replaceable page‑number symbols, apply it to
// all pages, update pagination, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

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
            // Create a HeaderFooter object that will be used as a footer.
            HeaderFooter footer = new HeaderFooter();

            // TextFragment containing the replaceable page‑number symbols.
            TextFragment tf = new TextFragment("Page $p of $P");
            tf.TextState.Font = FontRepository.FindFont("Arial");
            tf.TextState.FontSize = 12;
            tf.TextState.FontStyle = FontStyles.Bold;
            tf.TextState.ForegroundColor = Aspose.Pdf.Color.Gray;
            tf.TextState.HorizontalAlignment = HorizontalAlignment.Center;

            // Add the fragment to the Footer's Paragraphs collection.
            footer.Paragraphs.Add(tf);

            // Apply the same footer to every page.
            foreach (Page page in doc.Pages)
            {
                page.Footer = footer;
            }

            // Refresh pagination so $p/$P placeholders are replaced with real numbers.
            doc.Pages.UpdatePagination();

            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with footers to '{outputPath}'.");
    }
}
