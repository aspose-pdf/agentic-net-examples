// Iterate over absorber.TableList and write the total number of detected tables to TablesCount.txt.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "TablesCount.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // TableAbsorber is the correct API to detect tables in a PDF
            TableAbsorber tableAbsorber = new TableAbsorber();

            // Visit each page individually – TableAbsorber.Visit expects a Page object
            foreach (Page page in pdfDoc.Pages)
            {
                tableAbsorber.Visit(page);
            }

            // The number of detected tables across all pages
            int tablesCount = tableAbsorber.TableList.Count;

            // Write the count to a text file
            File.WriteAllText(outputTxtPath, tablesCount.ToString());

            Console.WriteLine($"Detected tables: {tablesCount}");
            Console.WriteLine($"Count written to: {outputTxtPath}");
        }
    }
}
