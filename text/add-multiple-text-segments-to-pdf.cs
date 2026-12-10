// Add Multiple Text Segments to a PDF with TextFragment
//
// Demonstrates loading a PDF, creating a TextFragment containing several TextSegments with
// different fonts and colors, adding it to a page, and saving the result.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextFragment that will hold multiple TextSegments
            TextFragment fragment = new TextFragment();

            // First text segment
            TextSegment segment1 = new TextSegment("Hello, ");
            segment1.TextState.Font = FontRepository.FindFont("Arial");
            segment1.TextState.FontSize = 12;
            segment1.TextState.ForegroundColor = Aspose.Pdf.Color.Black;
            fragment.Segments.Add(segment1);

            // Second text segment
            TextSegment segment2 = new TextSegment("world!");
            segment2.TextState.Font = FontRepository.FindFont("Times New Roman");
            segment2.TextState.FontSize = 14;
            segment2.TextState.ForegroundColor = Aspose.Pdf.Color.FromRgb(0, 0.5, 0);
            fragment.Segments.Add(segment2);

            // Add the fragment (which now contains both segments) to the first page
            Page page = doc.Pages[1];
            page.Paragraphs.Add(fragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
