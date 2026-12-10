// Read TextBoxField Max Length from PDF and Save to File
//
// Demonstrates how to load a PDF, locate a TextBoxField named 'textbox2', read its MaxLen property,
// and write the value to a text file.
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
        const string pdfPath = "input.pdf";
        const string outputPath = "limits.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Retrieve the form field by name
            var field = doc.Form["textbox2"] as TextBoxField;
            if (field == null)
            {
                Console.Error.WriteLine("TextBoxField 'textbox2' not found.");
                return;
            }

            // Read the MaxLen property (correct property name for length cap)
            int maxLen = field.MaxLen;

            // Write the value to limits.txt
            File.WriteAllText(outputPath, maxLen.ToString());
            Console.WriteLine($"MaxLength of 'textbox2' saved to {outputPath}");
        }
    }
}
