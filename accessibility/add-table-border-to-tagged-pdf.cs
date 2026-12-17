// Style Table Borders in a Tagged PDF
//
// Loads a tagged PDF, finds all tables using TableAbsorber, applies a solid black border to the
// table and its cells, and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input_tagged.pdf";
        const string outputPath = "output_styled.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document is tagged – use TaggedContent property.
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("Document is not tagged. Saving unchanged PDF.");
                doc.Save(outputPath);
                return;
            }

            // Locate all tables on all pages using TableAbsorber.
            var absorber = new TableAbsorber();
            foreach (Page page in doc.Pages)
            {
                absorber.Visit(page);
            }

            // For each absorbed table create a new Table with the desired border style
            // and replace the original table with it.
            foreach (AbsorbedTable absorbed in absorber.TableList)
            {
                // Get the page that contains the absorbed table.
                Page page = doc.Pages[absorbed.PageNum];

                // Build a new Table that mirrors the original content.
                var newTable = new Table
                {
                    // Apply a solid black border of 1 point to the whole table and its cells.
                    Border = new BorderInfo(BorderSide.All, 1.0f, Color.Black),
                    DefaultCellBorder = new BorderInfo(BorderSide.All, 1.0f, Color.Black)
                };

                // Copy rows and cells from the absorbed table.
                foreach (var absorbedRow in absorbed.RowList)
                {
                    var newRow = newTable.Rows.Add();
                    foreach (var absorbedCell in absorbedRow.CellList)
                    {
                        // Concatenate all text fragments inside the cell.
                        string cellText = string.Concat(absorbedCell.TextFragments.Select(tf => tf.Text));
                        // Add the text to the new cell.
                        newRow.Cells.Add(cellText);
                    }
                }

                // Replace the original table with the newly created styled table.
                absorber.Replace(page, absorbed, newTable);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Styled PDF saved to '{outputPath}'.");
    }
}
