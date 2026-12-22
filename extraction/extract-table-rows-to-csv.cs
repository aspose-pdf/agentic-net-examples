// Extract Table Data from Tagged PDF to CSV
//
// Loads a tagged PDF, finds all table elements, extracts each cell's text, and writes the rows as
// comma‑separated values to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "output.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPdfPath))
            {
                // Ensure the document has a tagged structure (IsTagged does not exist; use TaggedContent null‑check)
                if (doc.TaggedContent == null)
                {
                    Console.Error.WriteLine("The PDF is not tagged; table extraction is not supported.");
                    return;
                }

                ITaggedContent taggedContent = doc.TaggedContent;

                // Find all tables in the document (recursive search)
                var tables = taggedContent.RootElement.FindElements<TableElement>(true);

                using (StreamWriter writer = new StreamWriter(outputCsvPath, false, System.Text.Encoding.UTF8))
                {
                    foreach (TableElement table in tables)
                    {
                        // Iterate over all rows (TableTRElement) in the table body
                        var rows = table.FindElements<TableTRElement>(true);
                        foreach (TableTRElement row in rows)
                        {
                            // Collect cell texts
                            var cells = row.FindElements<TableTDElement>(true);
                            string[] cellTexts = new string[cells.Count];
                            for (int i = 0; i < cells.Count; i++)
                            {
                                // Use ActualText if present; fallback to AlternativeText or empty string
                                string text = cells[i].ActualText;
                                if (string.IsNullOrEmpty(text))
                                    text = cells[i].AlternativeText ?? string.Empty;

                                // Escape double quotes for CSV
                                cellTexts[i] = $"\"{text.Replace("\"", "\"\"")}\"";
                            }

                            // Concatenate cells with commas and write as a CSV line
                            string csvLine = string.Join(",", cellTexts);
                            writer.WriteLine(csvLine);
                        }
                    }
                }

                Console.WriteLine($"CSV file created at '{outputCsvPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
