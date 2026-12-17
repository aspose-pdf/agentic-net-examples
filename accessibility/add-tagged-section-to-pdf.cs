// Add Section with Header and Paragraph to Tagged PDF
//
// Demonstrates loading a tagged PDF, creating a new section (DivElement) with a header and
// paragraph, attaching them to the structure tree, and saving the updated PDF.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing PDF (must be a tagged PDF)
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Optional: set language and title for the document
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Get the root of the structure tree (no cast needed)
            StructureElement root = taggedContent.RootElement;

            // Create a new section using a DivElement as a container
            DivElement section = taggedContent.CreateDivElement();
            root.AppendChild(section); // attach the section to the root

            // Add a header (level 1) to the new section
            HeaderElement header = taggedContent.CreateHeaderElement(1);
            header.SetText("New Section Header");
            section.AppendChild(header);

            // Add a paragraph to the new section
            ParagraphElement paragraph = taggedContent.CreateParagraphElement();
            paragraph.SetText("This paragraph is part of the newly created section.");
            section.AppendChild(paragraph);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}