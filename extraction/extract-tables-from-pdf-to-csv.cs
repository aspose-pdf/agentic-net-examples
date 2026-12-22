// Extract Tables from PDF and Save as CSV
//
// Shows how to locate tagged table elements in a PDF using Aspose.Pdf, iterate through header,
// body, and footer rows, and write each discovered table to a separate CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document is tagged; otherwise table extraction is not reliable
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("The PDF is not tagged. Table extraction may not be possible.");
                return;
            }

            ITaggedContent taggedContent = doc.TaggedContent;

            // Find all TableElement objects in the structure tree (recursive search)
            IList<TableElement> tables = taggedContent.RootElement.FindElements<TableElement>(true);

            int tableNumber = 1;
            foreach (TableElement table in tables)
            {
                string csvFileName = $"Table{tableNumber}.csv";

                using (StreamWriter writer = new StreamWriter(csvFileName))
                {
                    // Process header, body, and foot sections in order
                    ProcessTableSection(table, writer, typeof(TableTHeadElement));
                    ProcessTableSection(table, writer, typeof(TableTBodyElement));
                    ProcessTableSection(table, writer, typeof(TableTFootElement));
                }

                Console.WriteLine($"Extracted table {tableNumber} to {csvFileName}");
                tableNumber++;
            }

            if (tables.Count == 0)
            {
                Console.WriteLine("No tables were found in the PDF.");
            }
        }
    }

    // Helper method to process a specific table section (thead, tbody, tfoot)
    private static void ProcessTableSection(TableElement table, StreamWriter writer, Type sectionType)
    {
        foreach (Element child in table.ChildElements)
        {
            if (child.GetType() == sectionType)
            {
                // The section (e.g., TableTHeadElement) contains rows (TableTRElement)
                foreach (Element rowElem in child.ChildElements)
                {
                    if (rowElem is TableTRElement row)
                    {
                        List<string> cellValues = new List<string>();

                        // Cells can be TableTHElement (header) or TableTDElement (data)
                        foreach (Element cellElem in row.ChildElements)
                        {
                            string cellText = string.Empty;

                            if (cellElem is TableTHElement th)
                                cellText = th.ActualText ?? string.Empty;
                            else if (cellElem is TableTDElement td)
                                cellText = td.ActualText ?? string.Empty;

                            cellValues.Add(EscapeForCsv(cellText));
                        }

                        // Write the CSV line
                        writer.WriteLine(string.Join(",", cellValues));
                    }
                }
            }
        }
    }

    // CSV escaping: double quotes are escaped by doubling them, and the field is quoted if it contains
    // a comma, quote, or newline.
    private static string EscapeForCsv(string field)
    {
        if (field.Contains("\""))
            field = field.Replace("\"", "\"\"");

        if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
            field = $"\"{field}\"";

        return field;
    }
}
