// Add Custom Header to a Tagged PDF Section
//
// Demonstrates loading a tagged PDF, creating a new section with a custom header element, attaching
// it to the structure tree, and saving the updated document.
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
            ITaggedContent tagged = doc.TaggedContent;

            // Optional: set language and title for the document
            tagged.SetLanguage("en-US");
            tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Get the root of the structure tree (no cast required)
            StructureElement root = tagged.RootElement;

            // Create a new section (SectElement) to hold the header
            SectElement section = tagged.CreateSectElement();
            section.AlternativeText = "Custom section added by code";

            // Attach the new section to the root element
            root.AppendChild(section);

            // Create a HeaderElement (level 1) with custom text
            HeaderElement header = tagged.CreateHeaderElement(1);
            header.SetText("Custom Header Title");

            // NOTE: Explicit BDC tagging is no longer required in recent Aspose.Pdf versions.
            // The HeaderElement automatically generates the necessary tagging operators.

            // Attach the header to the newly created section
            section.AppendChild(header);

            // Save the modified PDF (no PreSave call needed)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}
