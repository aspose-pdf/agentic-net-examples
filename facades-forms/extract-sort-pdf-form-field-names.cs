// Extract and Sort PDF Form Field Names
//
// Demonstrates how to bind a PDF using Aspose.Pdf.Facades.Form, retrieve all form field names, sort
// them alphabetically, and write the list to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "sorted.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Bind the PDF to the Form facade (implements IDisposable)
        using (Form pdfForm = new Form())
        {
            pdfForm.BindPdf(inputPdfPath);

            // Retrieve all form field names via the FieldNames property
            string[] fieldNames = pdfForm.FieldNames;

            // Sort alphabetically
            var sortedNames = fieldNames.OrderBy(name => name, StringComparer.Ordinal).ToArray();

            // Write the sorted list to a text file
            File.WriteAllLines(outputTxtPath, sortedNames);
        }

        Console.WriteLine($"Alphabetical field names written to '{outputTxtPath}'.");
    }
}
