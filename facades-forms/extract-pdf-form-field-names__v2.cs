// Extract PDF Form Field Names and Save to Text File
//
// Demonstrates how to load a PDF with the Aspose.Pdf.Facades.Form facade, retrieve all form field
// names, and write them to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "field_names.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Load PDF and extract form field names
        using (Form form = new Form())
        {
            form.BindPdf(inputPdf);
            // The Form facade exposes field names via the FieldNames property (no GetFieldNames method).
            string[] fieldNames = form.FieldNames;
            File.WriteAllLines(outputTxt, fieldNames);
        }

        Console.WriteLine($"Form field names saved to '{outputTxt}'.");
    }
}
