// Extract Radio Button Options from PDF Form
//
// Shows how to load a PDF with Aspose.Pdf, iterate through its form fields, retrieve the option
// values of radio‑button fields, and write each field's options to a text file.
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
        const string pdfPath = "InputForm.pdf";
        const string outputPath = "RadioOptions.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document
        Document pdfDocument = new Document(pdfPath);

        // Ensure the document actually contains a form
        if (pdfDocument.Form == null || pdfDocument.Form.Fields == null)
        {
            Console.WriteLine("The PDF does not contain any form fields.");
            return;
        }

        // Open the output file
        using (StreamWriter writer = new StreamWriter(outputPath, false))
        {
            // Iterate over all fields in the form
            foreach (Field field in pdfDocument.Form.Fields)
            {
                // We are interested only in radio‑button fields
                if (field is RadioButtonField radioButton)
                {
                    // RadioButtonField.Options is an ArrayList of the possible values
                    var options = radioButton.Options;
                    if (options != null && options.Count > 0)
                    {
                        // Convert the ArrayList to a string array for easier handling
                        string[] optionValues = new string[options.Count];
                        for (int i = 0; i < options.Count; i++)
                        {
                            optionValues[i] = options[i]?.ToString() ?? string.Empty;
                        }

                        // Write "FieldName=Option1,Option2,Option3" to the text file
                        string line = $"{radioButton.PartialName}={string.Join(",", optionValues)}";
                        writer.WriteLine(line);
                    }
                }
            }
        }

        Console.WriteLine($"Radio button options have been written to '{outputPath}'.");
    }
}
