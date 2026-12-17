// Add Section to Tagged PDF
//
// Shows how to load a tagged PDF, create a new section with a paragraph using ITaggedContent,
// attach it to the structure tree, and save the updated document.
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
        const string inputPath  = "input_tagged.pdf";
        const string outputPath = "output_tagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Optional: set language and title for the document
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Get the root of the structure tree (no cast required)
            StructureElement root = taggedContent.RootElement;

            // Create a new section element using the ITaggedContent factory
            // (the method name is CreateSectElement according to the API)
            StructureElement section = taggedContent.CreateSectElement();

            // Add a paragraph inside the new section for demonstration
            ParagraphElement paragraph = taggedContent.CreateParagraphElement();
            paragraph.SetText("This is a newly added section with a paragraph.");
            section.AppendChild(paragraph); // attach paragraph to the section

            // Attach the new section to the root of the structure tree
            root.AppendChild(section); // AppendChild with a single argument

            // Save the modified PDF (no PreSave call required)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}