// Fill PDF Form Fields Using Aspose.Pdf.Facades.Form
//
// Demonstrates how to bind an existing PDF, fill its form fields (Name, Email, Phone) with sample
// data, and save the result as a new PDF using the Aspose.Pdf.Facades.Form class.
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
        const string outputPath = "MultiFill.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Form facade implements IDisposable – use a using block.
        using (Form pdfForm = new Form())
        {
            // Bind the existing PDF that contains the form fields.
            pdfForm.BindPdf(inputPath);

            // Fill the required fields. The correct method for the current Aspose.PDF version is FillField.
            pdfForm.FillField("Name", "John Doe");
            pdfForm.FillField("Email", "john.doe@example.com");
            pdfForm.FillField("Phone", "+1-555-123-4567");

            // Save the filled PDF to a new file.
            pdfForm.Save(outputPath);
        }

        Console.WriteLine($"Form fields filled and saved to '{outputPath}'.");
    }
}
