// Create Tagged PDF with Styled Headers and Paragraphs
//
// Shows how to load a PDF, add tagged header and paragraph elements with custom font styling, and
// save the document as an accessible tagged PDF.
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
        const string inputPath = "input.pdf";
        const string outputPath = "tagged_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and work with its tagged content
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has a TaggedContent object
            ITaggedContent taggedContent = doc.TaggedContent;

            // Optional: set language and title for the tagged PDF
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Get the root of the structure tree
            StructureElement root = taggedContent.RootElement;

            // ----- Create a Header element (level 1) -----
            HeaderElement header = taggedContent.CreateHeaderElement(1);
            header.SetText("Document Title");
            // Apply distinct font styling to the header via StructureTextState
            header.StructureTextState.Font = FontRepository.FindFont("Times New Roman");
            header.StructureTextState.FontSize = 24f;
            header.StructureTextState.FontStyle = FontStyles.Bold;
            header.StructureTextState.ForegroundColor = Color.Blue;
            // Attach the header to the root
            root.AppendChild(header);

            // ----- Create a Paragraph element -----
            ParagraphElement paragraph = taggedContent.CreateParagraphElement();
            paragraph.SetText("This is the first paragraph of the document. It demonstrates custom font styling applied to a paragraph element.");
            // Apply distinct font styling to the paragraph via StructureTextState
            paragraph.StructureTextState.Font = FontRepository.FindFont("Arial");
            paragraph.StructureTextState.FontSize = 12f;
            paragraph.StructureTextState.FontStyle = FontStyles.Regular;
            paragraph.StructureTextState.ForegroundColor = Color.Black;
            // Attach the paragraph to the root (as a sibling of the header)
            root.AppendChild(paragraph);

            // ----- Create a second Header element (level 2) -----
            HeaderElement subHeader = taggedContent.CreateHeaderElement(2);
            subHeader.SetText("Section Heading");
            subHeader.StructureTextState.Font = FontRepository.FindFont("Calibri");
            subHeader.StructureTextState.FontSize = 18f;
            subHeader.StructureTextState.FontStyle = FontStyles.Italic;
            subHeader.StructureTextState.ForegroundColor = Color.DarkGreen;
            root.AppendChild(subHeader);

            // ----- Create a second Paragraph element -----
            ParagraphElement secondParagraph = taggedContent.CreateParagraphElement();
            secondParagraph.SetText("This is a second paragraph under the section heading, with its own styling.");
            secondParagraph.StructureTextState.Font = FontRepository.FindFont("Helvetica");
            secondParagraph.StructureTextState.FontSize = 11f;
            // Underline is a separate boolean property, not a FontStyle flag
            secondParagraph.StructureTextState.Underline = true;
            secondParagraph.StructureTextState.ForegroundColor = Color.DarkRed;
            root.AppendChild(secondParagraph);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}
