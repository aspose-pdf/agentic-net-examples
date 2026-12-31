// Right-justify TextBox fields in PDF
//
// Shows how to load a PDF, iterate over its form fields, set each TextBox field's horizontal
// alignment to right, and save the updated document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "right_justified.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Iterate over all form fields and set right justification for text boxes
        foreach (Field field in doc.Form)
        {
            if (field is TextBoxField textBox)
            {
                // Use the correct property for horizontal alignment
                textBox.TextHorizontalAlignment = HorizontalAlignment.Right;
            }
        }

        // Save the updated PDF
        doc.Save(outputPath);

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
