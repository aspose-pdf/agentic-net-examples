// Check 'Agree' Checkbox in PDF and Save
//
// Loads a PDF, locates the form field named "Agree", marks the checkbox as checked, and saves the
// modified document as Agreement.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Agreement.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Find the checkbox field named "Agree" and check it
        if (doc.Form != null && doc.Form["Agree"] is CheckboxField checkBox)
        {
            checkBox.Checked = true; // set the checkbox to checked state
        }
        else
        {
            Console.Error.WriteLine("Checkbox field 'Agree' not found.");
        }

        // Save the updated PDF
        doc.Save(outputPath);

        Console.WriteLine($"Agreement PDF saved to '{outputPath}'.");
    }
}