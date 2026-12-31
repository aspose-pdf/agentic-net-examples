// Filter PDF Form Field Names Starting with 'A' and Save to Text File
//
// Demonstrates how to bind a PDF using Aspose.Pdf.Facades.Form, retrieve form field names, filter
// those that begin with the letter 'A', and write the filtered list to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "filtered.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Bind the PDF using the Form facade
        using (Form pdfForm = new Form())
        {
            pdfForm.BindPdf(inputPdf);

            // Collect field names that start with 'A'
            List<string> filteredNames = new List<string>();
            foreach (string name in pdfForm.FieldNames)
            {
                if (!string.IsNullOrEmpty(name) && name.StartsWith("A", StringComparison.Ordinal))
                {
                    filteredNames.Add(name);
                }
            }

            // Save the filtered field names to a text file
            File.WriteAllLines(outputTxt, filteredNames);
        }

        Console.WriteLine($"Filtered field names saved to '{outputTxt}'.");
    }
}
