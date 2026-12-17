// Create Nested Tagged Structure with Headings and Paragraphs
//
// Demonstrates building a two‑level heading hierarchy with three paragraphs using Aspose.Pdf's
// tagged content API and saving the PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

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
        const string outputPath = "output.pdf";

        // Create a new PDF document and ensure it is disposed properly
        using (Document doc = new Document())
        {
            // Add a blank page (required for a valid PDF)
            Page page = doc.Pages.Add();

            // Optional: add some visible content so the page is not empty
            TextFragment tf = new TextFragment("Sample content");
            page.Paragraphs.Add(tf);

            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle("Nested Structure Example");

            // Root element of the structure tree
            StructureElement root = taggedContent.RootElement;

            // First level heading (H1)
            HeaderElement heading1 = taggedContent.CreateHeaderElement(1);
            heading1.SetText("Heading Level 1");
            root.AppendChild(heading1); // attach to root

            // Second level heading (H2) under the first heading
            HeaderElement heading2 = taggedContent.CreateHeaderElement(2);
            heading2.SetText("Heading Level 2");
            heading1.AppendChild(heading2); // attach to H1

            // Three paragraphs under the second heading
            for (int i = 1; i <= 3; i++)
            {
                ParagraphElement para = taggedContent.CreateParagraphElement();
                para.SetText($"Paragraph {i} under Heading Level 2.");
                heading2.AppendChild(para); // attach to H2
            }

            // Save the PDF (no PreSave call needed)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}