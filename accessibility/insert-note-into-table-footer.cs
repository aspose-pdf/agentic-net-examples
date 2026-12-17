// Insert Note into Table Footer of Tagged PDF
//
// Loads a tagged PDF, locates or creates a table footer, adds a Note element inside the footer, and
// saves the updated document. Demonstrates using Aspose.Pdf's tagged content API for accessibility
// structures.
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
        const string inputPath = "input_tagged.pdf";
        const string outputPath = "output_tagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content of the document
            ITaggedContent tagged = doc.TaggedContent;

            // Attempt to locate an existing table footer (TableTFootElement)
            TableTFootElement foot = null;
            var footers = tagged.RootElement.FindElements<TableTFootElement>(true);
            if (footers != null && footers.Count > 0)
                foot = footers[0];

            if (foot == null)
            {
                // No existing footer found – create a new table with a footer
                TableElement table = tagged.CreateTableElement();
                table.AlternativeText = "Generated table with footer";

                // Append the new table to the document root
                StructureElement root = tagged.RootElement;
                root.AppendChild(table);

                // Create the footer element and attach it to the table
                foot = tagged.CreateTableTFootElement();
                table.AppendChild(foot);
            }

            // Create a Note element and insert it into the footer
            NoteElement note = tagged.CreateNoteElement();
            note.SetText("This is a note inside the table footer.");
            foot.AppendChild(note);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}