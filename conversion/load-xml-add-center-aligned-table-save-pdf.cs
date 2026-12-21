// Create Center-Aligned Table from XML and Save as PDF
//
// Loads a PDF document from an XML file, adds a center‑aligned table with header and data rows, and
// saves the result as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string xmlPath = "input.xml";
        const string outputPdf = "output.pdf";

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Load the XML representation of a PDF document
        using (Document doc = new Document(xmlPath))
        {
            // Ensure there is at least one page to host the table
            if (doc.Pages.Count == 0)
                doc.Pages.Add();

            // Create a table and set its alignment to center
            Aspose.Pdf.Table table = new Aspose.Pdf.Table
            {
                Alignment = Aspose.Pdf.HorizontalAlignment.Center,
                // Define three equal-width columns
                ColumnWidths = "100 100 100"
            };

            // Add a header row
            Aspose.Pdf.Row header = table.Rows.Add();
            header.Cells.Add("Column 1");
            header.Cells.Add("Column 2");
            header.Cells.Add("Column 3");

            // Add a data row
            Aspose.Pdf.Row data = table.Rows.Add();
            data.Cells.Add("A");
            data.Cells.Add("B");
            data.Cells.Add("C");

            // Insert the table into the first page's paragraph collection
            doc.Pages[1].Paragraphs.Add(table);

            // Save the modified document as PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}