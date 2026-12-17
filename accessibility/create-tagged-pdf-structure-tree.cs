// Create Tagged PDF Structure with Paragraph, Figure, and Table
//
// Loads an existing PDF, enables tagged content, builds a logical structure tree by adding
// paragraph, figure, and table elements, and saves the document as a tagged PDF.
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

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Access tagged content (creates a tagged structure if none exists)
                ITaggedContent taggedContent = doc.TaggedContent;
                taggedContent.SetLanguage("en-US");
                taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

                // Root element of the structure tree (no cast required)
                StructureElement root = taggedContent.RootElement;

                // Create a paragraph element and add it to the root
                ParagraphElement paragraph = taggedContent.CreateParagraphElement();
                paragraph.SetText("This is the first paragraph in the tagged PDF.");
                root.AppendChild(paragraph);

                // Create a figure element (image placeholder) and nest it under the paragraph
                FigureElement figure = taggedContent.CreateFigureElement();
                figure.AlternativeText = "Description of the figure image.";
                paragraph.AppendChild(figure);

                // Create a table element and add it to the root
                TableElement table = taggedContent.CreateTableElement();
                table.AlternativeText = "Sample data table.";
                root.AppendChild(table);

                // Build table header row
                TableTHeadElement thead = taggedContent.CreateTableTHeadElement();
                table.AppendChild(thead);
                TableTRElement headerRow = taggedContent.CreateTableTRElement();
                thead.AppendChild(headerRow);

                TableTHElement th1 = taggedContent.CreateTableTHElement();
                th1.SetText("Column A");
                headerRow.AppendChild(th1);

                TableTHElement th2 = taggedContent.CreateTableTHElement();
                th2.SetText("Column B");
                headerRow.AppendChild(th2);

                // Build table body row
                TableTBodyElement tbody = taggedContent.CreateTableTBodyElement();
                table.AppendChild(tbody);
                TableTRElement bodyRow = taggedContent.CreateTableTRElement();
                tbody.AppendChild(bodyRow);

                TableTDElement td1 = taggedContent.CreateTableTDElement();
                td1.SetText("Row 1, Cell 1");
                bodyRow.AppendChild(td1);

                TableTDElement td2 = taggedContent.CreateTableTDElement();
                td2.SetText("Row 1, Cell 2");
                bodyRow.AppendChild(td2);

                // Save the modified PDF (no PreSave call needed)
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