// Add Section with Hyperlink to Tagged PDF
//
// Demonstrates loading a tagged PDF, creating a new section with a paragraph and a clickable link,
// attaching it to the structure tree, and saving the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;
using Aspose.Pdf.Annotations; // for WebHyperlink

class Program
{
    static void Main()
    {
        const string inputPath  = "input_tagged.pdf";
        const string outputPath = "output_tagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing tagged PDF
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Optional: set language and title for the document
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle("Document with added section and link");

            // Get the root of the structure tree
            StructureElement root = taggedContent.RootElement;

            // Create a new section (using a DivElement as a generic container)
            DivElement section = taggedContent.CreateDivElement();
            section.AlternativeText = "Additional information section";
            root.AppendChild(section); // attach section to the root

            // Create a paragraph inside the section
            ParagraphElement paragraph = taggedContent.CreateParagraphElement();
            paragraph.SetText("For more details, visit "); // initial text
            section.AppendChild(paragraph); // attach paragraph to the section

            // Create a link element inside the paragraph
            LinkElement link = taggedContent.CreateLinkElement();
            link.SetText("Aspose.PDF website");          // visible link text
            link.Hyperlink = new WebHyperlink("https://www.aspose.com/pdf"); // target URL
            // Optionally set accessible name/description
            link.Title = "Aspose.PDF website";
            link.AlternativeText = "Link to Aspose.PDF website";
            // Attach the link to the paragraph
            paragraph.AppendChild(link);
            
            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}
