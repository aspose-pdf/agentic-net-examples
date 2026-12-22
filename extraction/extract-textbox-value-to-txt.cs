// Extract TextBox Field Value from PDF and Save to Text File
//
// Demonstrates how to read the value of a PDF TextBox form field named "textbox1" using Aspose.Pdf
// and write that value to a plain .txt file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string txtPath = "output.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Retrieve the TextBox field named "textbox1"
            TextBoxField textBox = doc.Form["textbox1"] as TextBoxField;
            if (textBox == null)
            {
                Console.Error.WriteLine("Textbox field 'textbox1' not found.");
                return;
            }

            // Get the field's value
            string fieldValue = textBox.Value;

            // Write the value to a plain text file (avoid Document.Save with .txt extension)
            File.WriteAllText(txtPath, fieldValue);
        }

        Console.WriteLine($"Textbox value saved to '{txtPath}'.");
    }
}