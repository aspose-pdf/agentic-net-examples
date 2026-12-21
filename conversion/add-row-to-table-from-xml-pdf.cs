// Add Table Row to PDF from XML
//
// The example loads an XML file as a PDF document, accesses the tagged structure, creates or finds
// a table, adds a new row with two cells, and saves the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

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

        try
        {
            // Load the XML file as a PDF document
            XmlLoadOptions loadOptions = new XmlLoadOptions();
            using (Document doc = new Document(xmlPath, loadOptions))
            {
                // Access the tagged content (structure tree)
                ITaggedContent tagged = doc.TaggedContent;

                // Locate an existing TableElement; if none, create a new one at the root
                TableElement table = null;
                var tables = tagged.RootElement.FindElements<TableElement>(true);
                if (tables.Count > 0)
                {
                    table = tables[0];
                }
                else
                {
                    table = tagged.CreateTableElement();
                    tagged.RootElement.AppendChild(table);
                }

                // Ensure the table has a TBody; create one if missing
                TableTBodyElement tbody = null;
                var bodies = table.FindElements<TableTBodyElement>(true);
                if (bodies.Count > 0)
                {
                    tbody = bodies[0];
                }
                else
                {
                    tbody = tagged.CreateTableTBodyElement();
                    table.AppendChild(tbody);
                }

                // Create a new row (TableTRElement)
                TableTRElement newRow = tagged.CreateTableTRElement();

                // Create first cell and set its text
                TableTDElement cell1 = tagged.CreateTableTDElement();
                cell1.SetText("Cell 1");
                newRow.AppendChild(cell1);

                // Create second cell and set its text
                TableTDElement cell2 = tagged.CreateTableTDElement();
                cell2.SetText("Cell 2");
                newRow.AppendChild(cell2);

                // Append the new row to the table body
                tbody.AppendChild(newRow);

                // Save the modified PDF
                doc.Save(outputPdf);
            }

            Console.WriteLine($"PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}