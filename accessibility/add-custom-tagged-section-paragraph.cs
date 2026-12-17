// Add Custom Tagged Section and Paragraph to PDF
//
// Shows how to load a tagged PDF, create a SectElement and ParagraphElement with custom text,
// attach them to the logical structure tree, and save the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;          // ITaggedContent, etc.
using Aspose.Pdf.LogicalStructure; // StructureElement, SectElement, ParagraphElement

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface
            ITaggedContent tagged = doc.TaggedContent;

            // Optional: set language and title for the tagged PDF
            tagged.SetLanguage("en-US");
            tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Get the root of the structure tree
            StructureElement root = tagged.RootElement;

            // Create a new section (SectElement) – there is no DivElement in the API
            SectElement section = tagged.CreateSectElement();
            // No explicit BDC tagging is required – the element class handles it internally

            // Create a paragraph element with custom text
            ParagraphElement paragraph = tagged.CreateParagraphElement();
            paragraph.SetText("This is a new paragraph added to a custom section.");
            // No explicit BDC tagging is required for the paragraph either

            // Attach the paragraph to the section, then the section to the root
            section.AppendChild(paragraph);
            root.AppendChild(section);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}
