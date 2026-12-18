// Add Text, Highlight and Figure Annotations, Then Delete Highlight
//
// The example loads a PDF, adds accessible text, a highlight annotation and a figure element to the
// tagged structure, then removes the highlight annotation by index and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;
using Aspose.Pdf.Tagged;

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

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Add text to the first page
                Page page = doc.Pages[1];
                TextFragment tf = new TextFragment("Added accessible text.");
                tf.Position = new Position(100, 700);
                page.Paragraphs.Add(tf);

                // Add a highlight annotation
                Aspose.Pdf.Rectangle highlightRect = new Aspose.Pdf.Rectangle(100, 650, 300, 670);
                HighlightAnnotation highlight = new HighlightAnnotation(page, highlightRect)
                {
                    Color = Aspose.Pdf.Color.Yellow
                };
                page.Annotations.Add(highlight);

                // Add a figure element to the tagged structure (if the PDF is tagged)
                if (doc.TaggedContent != null)
                {
                    ITaggedContent tagged = doc.TaggedContent;
                    // Use dynamic to avoid compile‑time dependency on StructureElement / FigureElement types
                    dynamic root = tagged.RootElement;
                    dynamic figure = tagged.CreateFigureElement();
                    figure.AlternativeText = "Sample figure description.";
                    root.AppendChild(figure);
                }

                // Delete the first highlight annotation by index
                int highlightIndex = -1;
                for (int i = 0; i < page.Annotations.Count; i++)
                {
                    if (page.Annotations[i] is HighlightAnnotation)
                    {
                        highlightIndex = i;
                        break;
                    }
                }
                if (highlightIndex >= 0)
                {
                    var annToRemove = page.Annotations[highlightIndex];
                    page.Annotations.Remove(annToRemove);
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
