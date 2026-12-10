// Append Combined Text Paragraph to PDF
//
// The example loads an existing PDF, creates several TextFragment objects, combines them into a
// TextParagraph, and appends the paragraph to the first page using TextBuilder before saving the
// document.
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create individual text fragments
            TextFragment fragment1 = new TextFragment("Hello, ");
            TextFragment fragment2 = new TextFragment("world");
            TextFragment fragment3 = new TextFragment("! This is a combined paragraph.");

            // Optionally set formatting on fragments (font, size, color, etc.)
            // fragment1.TextState.Font = FontRepository.FindFont("Arial");
            // fragment1.TextState.FontSize = 12;
            // fragment1.TextState.ForegroundColor = Color.Black;

            // Build a TextParagraph and add fragments as separate lines
            TextParagraph paragraph = new TextParagraph();
            // Define where the paragraph will be placed on the page
            paragraph.Rectangle = new Rectangle(72, 500, 400, 720);
            // Enable word‑wrap (optional)
            paragraph.FormattingOptions.WrapMode = TextFormattingOptions.WordWrapMode.ByWords;

            paragraph.AppendLine(fragment1);
            paragraph.AppendLine(fragment2);
            paragraph.AppendLine(fragment3);

            // Use TextBuilder to append the paragraph to the first page
            Page firstPage = doc.Pages[1];
            TextBuilder builder = new TextBuilder(firstPage);
            builder.AppendParagraph(paragraph);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
