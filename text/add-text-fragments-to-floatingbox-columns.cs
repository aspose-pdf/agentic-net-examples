// Add Text Fragments to a FloatingBox with Columns
//
// The example loads an existing PDF, creates a FloatingBox with two columns and custom column
// spacing, adds multiple TextFragment objects to it, and saves the modified document.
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

        using (Document doc = new Document(inputPath))
        {
            Page page = doc.Pages[1];

            // Create a FloatingBox with explicit size and absolute positioning
            FloatingBox box = new FloatingBox(400, 200)
            {
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = 100,
                Top = 600,
                ColumnInfo = new ColumnInfo
                {
                    ColumnCount = 2,
                    ColumnSpacing = "15"
                }
            };

            // Create several TextFragments
            TextFragment tf1 = new TextFragment("First piece of text.");
            TextFragment tf2 = new TextFragment("Second piece of text.");
            TextFragment tf3 = new TextFragment("Third piece of text.");

            // Add the fragments to the FloatingBox
            box.Paragraphs.Add(tf1);
            box.Paragraphs.Add(tf2);
            box.Paragraphs.Add(tf3);

            // Insert the FloatingBox into the page
            page.Paragraphs.Add(box);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
