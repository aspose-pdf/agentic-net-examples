// Add Accessible Span to Tagged PDF
//
// Shows how to load a tagged PDF, create a paragraph and span element, attach them to the structure
// tree, and save the PDF with updated accessibility metadata.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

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
                // Access tagged content and set basic properties
                ITaggedContent tagged = doc.TaggedContent;
                tagged.SetLanguage("en-US");
                tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

                // Root of the structure tree
                StructureElement root = tagged.RootElement;

                // Create a new paragraph element
                ParagraphElement paragraph = tagged.CreateParagraphElement();

                // Create a span element with the desired text
                SpanElement span = tagged.CreateSpanElement();
                span.SetText("This is a new accessible span inside a paragraph.");

                // Build the hierarchy: span -> paragraph -> root
                paragraph.AppendChild(span);
                root.AppendChild(paragraph);

                // Save the updated PDF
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