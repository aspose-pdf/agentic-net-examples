// Update TextBox Field in PDF Form
//
// Demonstrates loading a PDF form, locating a TextBoxField named 'Name', setting its value to
// 'Bob', and saving the modified document.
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
        const string inputPath  = "BlankForm.pdf";
        const string outputPath = "UpdatedForm.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF form inside a using block for deterministic disposal
        using (Document pdfDocument = new Document(inputPath))
        {
            // Access the textbox field named "Name"
            if (pdfDocument.Form["Name"] is TextBoxField nameField)
            {
                // Set the field value to "Bob"
                nameField.Value = "Bob";
            }
            else
            {
                Console.Error.WriteLine("TextBoxField 'Name' not found in the form.");
            }

            // Save the updated PDF
            pdfDocument.Save(outputPath);
        }

        Console.WriteLine($"Form updated and saved to '{outputPath}'.");
    }
}