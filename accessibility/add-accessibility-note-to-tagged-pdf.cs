// Add Accessibility Note to Tagged PDF
//
// Shows how to load a tagged PDF, create a NoteElement, insert it into the structure tree, and save
// the updated document.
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

            // Create a Note element and set its text
            NoteElement note = tagged.CreateNoteElement();
            note.SetText("This is an accessibility note.");

            // Append the note to the root of the structure tree
            StructureElement root = tagged.RootElement;
            root.AppendChild(note);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF with NoteElement saved to '{outputPath}'.");
    }
}