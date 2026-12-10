// Set RadioButton Field Value and Tooltip in PDF
//
// Demonstrates loading a PDF, locating a radio button form field, setting its selected value to
// 'PayPal', adding a tooltip via the AlternateName property, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath  = "PaymentForm.pdf";
        const string outputPath = "PaymentMethodPayPal.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Locate the radio button field named "Method"
            RadioButtonField methodField = doc.Form["Method"] as RadioButtonField;
            if (methodField == null)
            {
                Console.Error.WriteLine("RadioButtonField 'Method' not found in the PDF.");
                return;
            }

            // Set the selected value to "PayPal"
            methodField.Value = "PayPal";

            // Add a tooltip (alternate name) to the field
            methodField.AlternateName = "Select PayPal as the payment method";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}