// Sort PDF Form Field Names Descending and Save to Text File
//
// Demonstrates opening a PDF with Aspose.Pdf.Facades.Form, retrieving the form field names, sorting
// them in descending order, and writing the sorted list to a text file.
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
        const string pdfPath = "input.pdf";
        const string outputPath = "sorted_desc.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Open the PDF using Aspose.Pdf.Facades.Form
        using (Form form = new Form())
        {
            // Bind the PDF file to the facade
            form.BindPdf(pdfPath);

            // Retrieve field names via the FieldNames property (no GetFieldNames method exists)
            string[] fieldNames = form.FieldNames;

            // Sort field names in descending order
            var sortedNames = fieldNames.OrderByDescending(name => name).ToArray();

            // Save the sorted list to a text file
            File.WriteAllLines(outputPath, sortedNames);
        }

        Console.WriteLine($"Sorted field names saved to '{outputPath}'.");
    }
}
