// Update Email TextBoxField Value and Tooltip in PDF Form
//
// Demonstrates how to load a PDF, locate a TextBoxField named 'Email', set its value, add a tooltip
// via the AlternateName property, and save the updated document.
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
        const string inputPath  = "ContactInfo.pdf";
        const string outputPath = "ContactInfoUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Find the TextBoxField named "Email"
            TextBoxField emailField = doc.Form["Email"] as TextBoxField;
            if (emailField == null)
            {
                Console.Error.WriteLine("TextBoxField 'Email' not found in the document.");
                return;
            }

            // Set the field value
            emailField.Value = "contact@example.com";

            // Add a tooltip (displayed as alternate name)
            emailField.AlternateName = "Enter your email address";

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}