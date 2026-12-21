// Convert PDF to Excel with Blank Column
//
// Demonstrates converting a PDF document to an XLSX workbook using Aspose.Pdf while inserting a
// blank column as the first column in the resulting Excel file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "specifications.pdf";
        const string outputPath = "specifications_blank.xlsx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure Excel save options: insert a blank column at the first position
            // and explicitly set the output format to XLSX.
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                InsertBlankColumnAtFirst = true,
                Format = ExcelSaveOptions.ExcelFormat.XLSX
            };

            // Save the PDF as an Excel workbook using the configured options.
            pdfDoc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}