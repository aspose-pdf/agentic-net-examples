// Create a PDF, add a page, iterate paragraphs, tag with a Span using Tag(bdc), and save as
// ParagraphSpanned.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;
using Aspose.Pdf.Operators; // needed for BDC operator

class Program
{
    static void Main()
    {
        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a single page
            Page page = doc.Pages.Add();

            // Add several paragraphs (as TextFragment objects) to the page
            page.Paragraphs.Add(new TextFragment("First paragraph."));
            page.Paragraphs.Add(new TextFragment("Second paragraph."));
            page.Paragraphs.Add(new TextFragment("Third paragraph."));

            // Access the tagged content API
            ITaggedContent taggedContent = doc.TaggedContent;
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle("ParagraphSpanned");

            // Root element of the structure tree
            StructureElement root = taggedContent.RootElement;

            // Iterate over each paragraph and create a Span element with a BDC tag
            foreach (TextFragment tf in page.Paragraphs)
            {
                // Create a Span element via the factory
                SpanElement span = taggedContent.CreateSpanElement();

                // Create a BDC operator with the desired tag name and assign it
                BDC bdc = new BDC("Span");
                span.Tag(bdc);

                // Set the text of the span to match the paragraph text
                span.SetText(tf.Text);

                // Attach the span to the root of the structure tree
                root.AppendChild(span);
            }

            // Save the resulting PDF
            doc.Save("ParagraphSpanned.pdf");
        }
    }
}
