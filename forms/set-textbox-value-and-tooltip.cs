// Set TextBox Field Value and Tooltip in PDF Form
//
// Loads a PDF form, finds the TextBoxField named "Username", sets its value to "admin" and adds a
// tooltip via the AlternateName property, then saves the updated document.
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
        const string inputPath = "UserForm.pdf";
        const string outputPath = "UserFormUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Retrieve the textbox field named "Username"
            TextBoxField usernameField = doc.Form["Username"] as TextBoxField;
            if (usernameField != null)
            {
                // Set the field value
                usernameField.Value = "admin";

                // Add a tooltip via the AlternateName property
                usernameField.AlternateName = "Enter your username";
            }
            else
            {
                Console.Error.WriteLine("TextBoxField 'Username' not found.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}