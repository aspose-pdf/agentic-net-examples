// Update PDF Form TextBox Value and Tooltip
//
// The example loads an existing PDF, accesses the TextBox form field named 'Amount', sets its value
// to '1000' and adds a tooltip via the AlternateName property, then saves the modified document.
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
        const string inputPath = "Invoice.pdf";
        const string outputPath = "InvoiceUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Access the form field named "Amount"
                TextBoxField amountField = doc.Form["Amount"] as TextBoxField;
                if (amountField != null)
                {
                    // Set the field value
                    amountField.Value = "1000";

                    // Add a tooltip via the AlternateName property
                    amountField.AlternateName = "Total amount due";
                }
                else
                {
                    Console.Error.WriteLine("TextBoxField 'Amount' not found.");
                }

                // Save the updated PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}