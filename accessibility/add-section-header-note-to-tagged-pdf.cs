// Add Section with Header and Note to a Tagged PDF
//
// Loads an existing PDF, creates a new section element with a level‑1 header and a note, attaches
// them to the tagged structure tree, and saves the updated accessible PDF.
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
        const string outputPath = "output_tagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content of the PDF
            ITaggedContent tagged = doc.TaggedContent;

            // Set language and title for the tagged PDF
            tagged.SetLanguage("en-US");
            tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Root element of the structure tree
            StructureElement root = tagged.RootElement;

            // Create a new Section element (SectElement) using the correct factory method
            SectElement section = tagged.CreateSectElement();
            // SectElement does not have SetText; use ActualText to assign visible text
            section.ActualText = "New Section";

            // Create a Header element (level 1) inside the section
            HeaderElement header = tagged.CreateHeaderElement(1);
            header.SetText("Section Header");

            // Create a Note element inside the header
            NoteElement note = tagged.CreateNoteElement();
            // NoteElement also uses ActualText for its content
            note.ActualText = "This is a note inside the header.";

            // Build the hierarchy: Section -> Header -> Note
            section.AppendChild(header);
            header.AppendChild(note);
            root.AppendChild(section);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}
