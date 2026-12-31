// Fill Radio Button Field in PDF Form
//
// Demonstrates loading a PDF, accessing a radio‑button form field, setting its value to
// "CreditCard", and saving the updated document.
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
        const string outputPath = "PaymentFilled.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        Document pdfDoc = new Document(inputPath);

        // Ensure automatic recalculation of form fields (optional but common).
        pdfDoc.Form.AutoRecalculate = true;

        // Find the radio‑button field "PaymentMethod" and set its value to "CreditCard".
        // The value must match the export value of the desired radio button.
        if (pdfDoc.Form["PaymentMethod"] is RadioButtonField paymentMethodField)
        {
            paymentMethodField.Value = "CreditCard";
        }
        else
        {
            Console.Error.WriteLine("Radio button field 'PaymentMethod' not found.");
        }

        // Save the modified PDF.
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Filled PDF saved to '{outputPath}'.");
    }
}
