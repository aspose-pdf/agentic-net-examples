// Create Multi-Page Table from XML and Save as PDF
//
// Loads an XML file, builds an Aspose.Pdf Table that can break across pages, and saves the result
// as a PDF document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string xmlPath      = "data.xml";          // source XML with table data
        const string outputPdf    = "output.pdf";        // resulting PDF

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Load XML document (no Aspose.Pdf involvement yet)
        XDocument xDoc = XDocument.Load(xmlPath);

        // Create a new PDF document
        using (Document pdfDoc = new Document())
        {
            // Add a blank page to host the table
            Page page = pdfDoc.Pages.Add();

            // Create a table that is allowed to break across pages
            Table table = new Table
            {
                IsBroken = true,                     // enable spanning multiple pages
                Border = new BorderInfo(BorderSide.All, 0.5f) // optional visual border
            };

            // Define column widths (example: three equal columns)
            table.ColumnWidths = "33% 33% 34%";

            // Iterate over XML rows and populate the table
            foreach (XElement rowElem in xDoc.Root.Elements("Row"))
            {
                // Add a new row to the table
                Row row = table.Rows.Add();

                // For each cell element inside the Row, add a cell to the table row
                foreach (XElement cellElem in rowElem.Elements("Cell"))
                {
                    // Create a text fragment for the cell content
                    TextFragment tf = new TextFragment(cellElem.Value ?? string.Empty);
                    // Add the text fragment to a new cell
                    row.Cells.Add(tf);
                }
            }

            // Add the table to the page's paragraph collection.
            // The table will automatically flow to subsequent pages if it exceeds the page height.
            page.Paragraphs.Add(table);

            // Save the PDF using the standard Save method inside the using block
            pdfDoc.Save(outputPdf);
        }

        Console.WriteLine($"PDF generated: {outputPdf}");
    }
}