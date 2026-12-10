// Update TextBoxField Value and Tooltip in PDF Form
//
// Demonstrates loading a PDF, locating a TextBoxField named "FirstName", setting its value to
// "John", adding a tooltip via the AlternateName property, and saving the updated document.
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
        const string inputPath  = "EmployeeDetails.pdf";
        const string outputPath = "EmployeeDetailsUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Locate the form field named "FirstName"
            // The Fields collection contains all form fields; we retrieve by name
            if (doc.Form != null && doc.Form[ "FirstName" ] is TextBoxField firstNameField)
            {
                // Set the field value
                firstNameField.Value = "John";

                // Add a tooltip (alternate name) to the field
                firstNameField.AlternateName = "First name of the employee";
            }
            else
            {
                Console.Error.WriteLine("TextBoxField 'FirstName' not found in the PDF.");
            }

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}