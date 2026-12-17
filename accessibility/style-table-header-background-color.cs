// Style Table Header Background Color in a Tagged PDF
//
// Loads a tagged PDF, locates all table header (TH) elements, applies a light‑gray background
// color, and saves the modified document.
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
        const string outputPath = "styled_table.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify the PDF is tagged; Document.IsTagged does not exist, use TaggedContent null‑check
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("Document is not tagged. Saving unchanged file.");
                doc.Save(outputPath);
                return;
            }

            // Access the tagged content interface
            ITaggedContent tagged = doc.TaggedContent;

            // Find all table header cells (TH elements) in the structure tree
            var headerCells = tagged.RootElement.FindElements<TableTHElement>(true);

            // Apply background color to each header cell
            foreach (TableTHElement th in headerCells)
            {
                th.BackgroundColor = Aspose.Pdf.Color.LightGray;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Styled PDF saved to '{outputPath}'.");
    }
}
