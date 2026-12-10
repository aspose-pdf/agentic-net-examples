// Remove All Text from a Specific PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, iterate over a page's content operators, delete every
// TextShowOperator to clear all text, and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const int pageNumber = 10; // page from which all text will be removed

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document using the core Aspose.Pdf API.
        Document pdf = new Document(inputPath);

        if (pageNumber < 1 || pageNumber > pdf.Pages.Count)
        {
            Console.Error.WriteLine($"Page {pageNumber} does not exist in the document.");
            return;
        }

        // Get the target page.
        Page page = pdf.Pages[pageNumber];

        // Iterate over the page's content operators backwards and remove any TextShowOperator.
        // The OperatorCollection (page.Contents) is 1‑based, so we start from Count and go down to 1.
        for (int i = page.Contents.Count; i >= 1; i--)
        {
            Operator op = page.Contents[i];
            if (op is TextShowOperator)
            {
                page.Contents.Delete(i);
            }
        }

        // Save the modified PDF.
        pdf.Save(outputPath);

        Console.WriteLine($"All text removed from page {pageNumber}. Saved to '{outputPath}'.");
    }
}
