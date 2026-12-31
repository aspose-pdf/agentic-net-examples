// Generate PDF Form Field Summary Report
//
// Binds a PDF to the Aspose.Pdf.Facades.Form facade, extracts all form field names, and writes a
// simple text summary report to a file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string reportPath = "report.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        // Bind the PDF to the Form facade
        using (Form pdfForm = new Form())
        {
            pdfForm.BindPdf(inputPdf);

            // Retrieve all field names from the form – use the FieldNames property (no GetFieldNames method)
            string[] fieldNames = pdfForm.FieldNames;

            // Build a simple text report
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Form Field Summary Report");
            sb.AppendLine($"Source PDF: {inputPdf}");
            sb.AppendLine($"Total fields: {fieldNames.Length}");
            sb.AppendLine();
            sb.AppendLine("Field Names:");
            foreach (string name in fieldNames)
            {
                sb.AppendLine(name);
            }

            // Write the report to a text file
            File.WriteAllText(reportPath, sb.ToString());
        }

        Console.WriteLine($"Report saved to '{reportPath}'.");
    }
}
