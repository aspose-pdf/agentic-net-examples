// Set TextBoxField Value in PDF Form
//
// Demonstrates loading a PDF, locating a TextBoxField named 'Comments', setting its value, and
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
        const string inputPath = "FeedbackForm.pdf";
        const string outputPath = "FeedbackUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the form exists and retrieve the TextBoxField named "Comments"
            if (doc.Form != null && doc.Form["Comments"] is TextBoxField commentsField)
            {
                // Set the field value
                commentsField.Value = "Great service";
            }
            else
            {
                Console.Error.WriteLine("TextBoxField 'Comments' not found in the PDF.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}