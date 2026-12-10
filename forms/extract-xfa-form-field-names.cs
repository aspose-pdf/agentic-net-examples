// Extract XFA Form Field Names from PDF
//
// Demonstrates loading a PDF with an XFA form, retrieving all XFA field names, writing them to a
// text file, and saving the unchanged PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input_xfa.pdf";
        const string txtOutputPath = "xfa_names.txt";
        const string pdfOutputPath = "xfa_names.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Access the XFA form; if none exists, report and exit
            var xfaForm = doc.Form?.XFA;
            if (xfaForm == null)
            {
                Console.Error.WriteLine("The PDF does not contain an XFA form.");
                return;
            }

            // Retrieve the collection of field names
            var fieldNames = xfaForm.FieldNames; // IEnumerable<string>

            // Write the field names to a text file
            File.WriteAllLines(txtOutputPath, fieldNames);

            // Save the (unchanged) PDF to the desired output file
            doc.Save(pdfOutputPath);
        }

        Console.WriteLine($"Field names written to '{txtOutputPath}'. PDF saved as '{pdfOutputPath}'.");
    }
}