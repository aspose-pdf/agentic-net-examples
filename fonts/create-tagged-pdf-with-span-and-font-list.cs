// Create Tagged PDF with Span and Export Font List
//
// Demonstrates how to generate a PDF, add a tagged Span element using BDC, and extract all fonts
// used in the document to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string outputPdfPath = "TaggedWithFonts.pdf";
        const string fontListPath = "FontNames.txt";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Set language and title for accessibility (optional)
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle("Document with Tagged Span and Font List");

            // Get the root structure element
            StructureElement root = taggedContent.RootElement;

            // Create a Span element, set its text, and attach it to the root
            SpanElement span = taggedContent.CreateSpanElement();
            span.SetText("This is a tagged span using BDC.");
            root.AppendChild(span);

            // OPTIONAL: add a visible paragraph to the page so the PDF is not empty
            TextFragment tf = new TextFragment("Visible content on the page.");
            tf.TextState.Font = FontRepository.FindFont("Arial");
            tf.TextState.FontSize = 12;
            page.Paragraphs.Add(tf);

            // Retrieve all fonts used in the document and write their names to a text file
            using (StreamWriter writer = new StreamWriter(fontListPath, false))
            {
                // Document does not expose a Fonts collection; use FontUtilities instead
                Aspose.Pdf.Text.Font[] fonts = doc.FontUtilities.GetAllFonts();
                foreach (Aspose.Pdf.Text.Font font in fonts)
                {
                    writer.WriteLine(font.FontName);
                }
            }

            // Save the tagged PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPdfPath}'.");
        Console.WriteLine($"Font list saved to '{fontListPath}'.");
    }
}
