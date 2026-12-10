// Create Tagged PDF with Embedded Font
//
// Demonstrates how to generate a PDF, add a tagged Span element, embed a font, and save the
// document as a tagged PDF using Aspose.PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "TaggedEmbedded.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Optional metadata
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle("Tagged PDF with Embedded Font");

            // Get the root structure element
            StructureElement root = taggedContent.RootElement;

            // Create a Span element and set its text
            SpanElement span = taggedContent.CreateSpanElement();
            const string spanText = "This is a tagged span with an embedded font.";
            span.SetText(spanText);

            // Append the span to the structure tree
            root.AppendChild(span);

            // Prepare a font and ensure it is embedded
            Font font = FontRepository.FindFont("Arial"); // replace with any installed font name
            font.IsEmbedded = true; // force embedding

            // Create a text fragment that uses the embedded font
            TextFragment tf = new TextFragment(spanText);
            tf.TextState.Font = font;
            tf.TextState.FontSize = 12;

            // Add the actual text to the page (Aspose.PDF automatically creates the necessary
            // marked‑content (BDC/EMC) operators when a structure element is linked to page content).
            page.Paragraphs.Add(tf);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
