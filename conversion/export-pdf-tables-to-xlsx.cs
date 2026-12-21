// Export PDF Tables to XLSX Workbook
//
// Shows how to configure ExcelSaveOptions and save a PDF document so that its tables are exported
// to an XLSX workbook.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputXlsx = "tables.xlsx";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPdf))
            {
                // ExcelSaveOptions defaults to XLSX format. The current Aspose.Pdf API does not expose
                // an ExportTableOnly property; tables are exported when the option is used.
                // If a newer version provides a TableExtractionMode property, it can be set to
                // extract tables only. For maximum compatibility we keep the options object empty.
                ExcelSaveOptions excelOpts = new ExcelSaveOptions();

                // Example for newer versions (uncomment if supported):
                // excelOpts.TableExtractionMode = ExcelSaveOptions.TableExtractionMode.ExtractTablesOnly;

                doc.Save(outputXlsx, excelOpts);
            }

            Console.WriteLine($"Tables exported to XLSX workbook: {outputXlsx}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
