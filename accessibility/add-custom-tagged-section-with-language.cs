// Add Custom Tagged Section with Language to PDF
//
// Loads a tagged PDF, creates a new section element with a custom BDC tag, sets its language, adds
// a paragraph, attaches the section to the structure tree, and saves the document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;
using Aspose.Pdf.Operators; // for BDC operator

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

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Access the tagged content of the PDF
                ITaggedContent tagged = doc.TaggedContent;

                // Create a new section element (SectElement)
                SectElement section = tagged.CreateSectElement();

                // Set a custom tag name for the new element using a BDC operator
                BDC customTag = new BDC("MyCustomSection");
                section.Tag(customTag);

                // Set the language for this section
                section.Language = "fr-FR";

                // Add a paragraph inside the new section
                ParagraphElement paragraph = tagged.CreateParagraphElement();
                paragraph.SetText("This is a custom section with French language.");
                section.AppendChild(paragraph);

                // Attach the new section to the root of the structure tree
                StructureElement root = tagged.RootElement;
                root.AppendChild(section);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
