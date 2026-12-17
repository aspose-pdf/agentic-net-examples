// Insert Span Element into Tagged PDF Paragraph
//
// Demonstrates loading a tagged PDF, creating a paragraph and a span element, inserting the span
// into the paragraph, attaching the paragraph to the document's structure tree, and saving the
// updated PDF.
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

        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content of the PDF
            ITaggedContent tagged = doc.TaggedContent;

            // Get the root structure element (no cast needed)
            StructureElement root = tagged.RootElement;

            // Create a new paragraph element
            ParagraphElement paragraph = tagged.CreateParagraphElement();
            paragraph.SetText("This is a paragraph with a span.");

            // Create a span element and set its text
            SpanElement span = tagged.CreateSpanElement();
            span.SetText("Inserted span text.");

            // Insert the span into the paragraph
            paragraph.AppendChild(span); // AppendChild with one argument

            // Attach the paragraph to the document's structure tree
            root.AppendChild(paragraph);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}