// Set Table Footer Vertical Alignment in a Tagged PDF
//
// Loads a tagged PDF, creates a table with header, body, and footer, sets the vertical alignment of
// the footer cells to bottom, and saves the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;
using Aspose.Pdf.Text;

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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // ----- Check if the PDF is tagged -----
            // The Document.IsTagged property does not exist. Use a null‑check on TaggedContent instead.
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("The PDF is not tagged. No structure will be modified.");
                doc.Save(outputPath);
                return;
            }

            // Access the tagged content (must be a tagged PDF)
            ITaggedContent taggedContent = doc.TaggedContent;

            // Root of the structure tree
            StructureElement root = taggedContent.RootElement;

            // Create a new table element (or locate an existing one)
            TableElement table = taggedContent.CreateTableElement();
            table.AlternativeText = "Sample table with footer alignment";
            root.AppendChild(table);

            // ----- Table Header (optional) -----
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

            // ----- Table Body (optional) -----
            TableTBodyElement tbody = taggedContent.CreateTableTBodyElement();
            table.AppendChild(tbody);
            TableTRElement bodyRow = taggedContent.CreateTableTRElement();
            tbody.AppendChild(bodyRow);
            TableTDElement td1 = taggedContent.CreateTableTDElement();
            td1.SetText("Data 1");
            bodyRow.AppendChild(td1);
            TableTDElement td2 = taggedContent.CreateTableTDElement();
            td2.SetText("Data 2");
            bodyRow.AppendChild(td2);

            // ----- Table Footer -----
            // Create the footer element
            TableTFootElement tfoot = taggedContent.CreateTableTFootElement();
            table.AppendChild(tfoot);

            // Create a row inside the footer
            TableTRElement footRow = taggedContent.CreateTableTRElement();
            tfoot.AppendChild(footRow);

            // Add cells to the footer row
            TableTDElement footCell1 = taggedContent.CreateTableTDElement();
            footCell1.SetText("Footer Left");
            // Set vertical alignment on the cell (TableTRElement does not expose VerticalAlignment)
            footCell1.VerticalAlignment = Aspose.Pdf.VerticalAlignment.Bottom;
            footRow.AppendChild(footCell1);

            TableTDElement footCell2 = taggedContent.CreateTableTDElement();
            footCell2.SetText("Footer Right");
            footCell2.VerticalAlignment = Aspose.Pdf.VerticalAlignment.Bottom;
            footRow.AppendChild(footCell2);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}
