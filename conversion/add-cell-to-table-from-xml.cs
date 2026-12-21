// Add Cell to Table in PDF from XML
//
// Loads a PDF structure from an XML file, inserts a new cell with specific text into an existing
// table row, and saves the modified document as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string xmlPath   = "input.xml";   // XML source describing a PDF
        const string pdfPath   = "output.pdf";  // Resulting PDF file

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Load the PDF structure from the XML file
        using (Document doc = new Document(xmlPath))
        {
            // Locate the first Table on the first page (adjust as needed)
            Table table = doc.Pages[1].Paragraphs
                                 .OfType<Table>()
                                 .FirstOrDefault();

            if (table == null)
            {
                Console.Error.WriteLine("No table found in the document.");
                return;
            }

            // Choose an existing row to modify (e.g., the first row)
            // Table.Rows uses zero‑based indexing
            Row targetRow = table.Rows[0];

            // Create a new cell with the desired content
            Cell newCell = new Cell();
            newCell.Paragraphs.Add(new TextFragment("Specific cell content"));

            // Add the cell to the selected row
            targetRow.Cells.Add(newCell);

            // Save the modified document as PDF
            doc.Save(pdfPath);
        }

        Console.WriteLine($"PDF saved to '{pdfPath}'.");
    }
}