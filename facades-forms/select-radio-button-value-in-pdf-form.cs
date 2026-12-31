// Fill Radio Button Group in PDF using Aspose.Pdf.Facades.Form
//
// Demonstrates how to open a PDF with Aspose.Pdf.Facades.Form, select the "Male" option of a radio
// button group named "Gender", and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "RadioFilled.pdf";
        const string radioFieldName = "Gender";   // name of the radio button group
        const string maleValue = "Male";          // export value of the "Male" option

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Form implements IDisposable, so wrap it in a using block
        using (Form form = new Form())
        {
            // Load the PDF document into the Form object
            form.BindPdf(inputPath);

            // Set the radio button group to the "Male" option
            form.FillField(radioFieldName, maleValue);

            // Save the modified PDF
            form.Save(outputPath);
        }

        Console.WriteLine($"Radio button filled and saved to '{outputPath}'.");
    }
}
