// Create Nested Tagged Structure in PDF
//
// Shows how to load an existing PDF, build a three‑level logical structure tree with headings and
// paragraphs using Aspose.Pdf.Tagged API, and save the document with the new accessibility tags.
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
        const string outputPath = "nested_structure.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF document
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content (creates a structure tree if absent)
            ITaggedContent tagged = doc.TaggedContent;

            // Optional: set language and title for the tagged PDF
            tagged.SetLanguage("en-US");
            tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Root element of the logical structure tree
            StructureElement root = tagged.RootElement;

            // Level 1 heading
            HeaderElement h1 = tagged.CreateHeaderElement(1);
            h1.SetText("Chapter 1: Introduction");
            root.AppendChild(h1);

            // Paragraph under level 1 heading
            ParagraphElement p1 = tagged.CreateParagraphElement();
            p1.SetText("This paragraph introduces the topic.");
            h1.AppendChild(p1);

            // Level 2 heading (child of level 1 heading)
            HeaderElement h2 = tagged.CreateHeaderElement(2);
            h2.SetText("Section 1.1: Background");
            h1.AppendChild(h2);

            // Paragraph under level 2 heading
            ParagraphElement p2 = tagged.CreateParagraphElement();
            p2.SetText("Background information goes here.");
            h2.AppendChild(p2);

            // Level 3 heading (child of level 2 heading)
            HeaderElement h3 = tagged.CreateHeaderElement(3);
            h3.SetText("Subsection 1.1.1: Details");
            h2.AppendChild(h3);

            // Paragraph under level 3 heading
            ParagraphElement p3 = tagged.CreateParagraphElement();
            p3.SetText("Detailed discussion of the subject.");
            h3.AppendChild(p3);

            // Save the modified PDF with the new structure tree
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with nested structure saved to '{outputPath}'.");
    }
}