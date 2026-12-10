// Set TextBox Field Value and Tooltip in PDF Form
//
// Demonstrates loading a PDF, locating a TextBox form field, assigning a value and a tooltip, and
// saving the updated document.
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
        const string inputPath = "RegistrationForm.pdf";
        const string outputPath = "RegistrationUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document within a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Retrieve the text box field named "FirstName"
            TextBoxField firstNameField = pdfDoc.Form["FirstName"] as TextBoxField;
            if (firstNameField != null)
            {
                // Set the field's value
                firstNameField.Value = "Emma";

                // Add a tooltip – the correct property is AlternateName
                firstNameField.AlternateName = "Enter your given name";
            }
            else
            {
                Console.Error.WriteLine("TextBoxField 'FirstName' not found.");
            }

            // Save the modified PDF
            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
