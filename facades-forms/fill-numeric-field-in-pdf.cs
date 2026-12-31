// Fill Quantity Field in PDF Using Aspose Form Facade
//
// Demonstrates how to bind a PDF to the Aspose.Pdf.Facades.Form class, fill a numeric field named
// "Quantity" with a value, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "QuantityFilled.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create a Form facade instance
        Form form = new Form();

        // Bind the PDF document to the Form object
        form.BindPdf(inputPath);

        // Fill the numeric field named "Quantity" with the value 100
        form.FillField("Quantity", "100");

        // Save the updated PDF
        form.Save(outputPath);

        Console.WriteLine($"Quantity field filled and saved to '{outputPath}'.");
    }
}