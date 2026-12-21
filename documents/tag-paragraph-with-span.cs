// Load a PDF, access TaggedContent, create a Span, tag a paragraph with the Span, and save as
// ParagraphTagged.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "ParagraphTagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Access the tagged content interface
                ITaggedContent tagged = doc.TaggedContent;

                // Optional: set language and title for the tagged PDF
                tagged.SetLanguage("en-US");
                tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

                // Get the root of the logical structure tree (no cast required)
                StructureElement root = tagged.RootElement;

                // Create a paragraph element and set its text
                ParagraphElement paragraph = tagged.CreateParagraphElement();
                paragraph.SetText("This is a paragraph that will contain a span.");

                // Create a span element via the factory method and set its text
                SpanElement span = tagged.CreateSpanElement();
                span.SetText("Span text inside paragraph.");

                // Attach the span to the paragraph
                paragraph.AppendChild(span);

                // Attach the paragraph to the root element
                root.AppendChild(paragraph);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
