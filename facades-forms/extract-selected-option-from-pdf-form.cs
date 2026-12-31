// Extract Selected Option from PDF Form and Save to Text
//
// Shows how to bind a PDF form with Aspose.Pdf.Facades.Form, read the current value of an
// OptionGroup field, and write that value to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormG.pdf";
        const string outputPath = "OptionGroupCurrent.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Bind the PDF form and extract the selected option
        using (Form form = new Form())
        {
            // Load the PDF containing the form fields
            form.BindPdf(pdfPath);

            // Retrieve the selected value of the option group directly.
            // Form.GetField returns the field's value as a string, so no .Value property is needed.
            string selectedValue = form.GetField("OptionGroup") ?? string.Empty;

            // Write the current selection to a text file
            File.WriteAllText(outputPath, selectedValue);
        }

        Console.WriteLine($"Current selection saved to '{outputPath}'.");
    }
}
