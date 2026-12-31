// Set Form Field Character Limit with FormEditor
//
// Shows how to load a PDF, bind it to the FormEditor facade, set a maximum character length for a
// form field, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output7.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // FormEditor is a Facades class (does not implement IDisposable, but we can still use it in a using block for clarity)
            using (FormEditor editor = new FormEditor())
            {
                // Bind the document to the FormEditor
                editor.BindPdf(doc);

                // Set the maximum length of the "PhoneNumber" field to 10 characters
                // The correct method name is SetFieldLimit (name, maxLength)
                editor.SetFieldLimit("PhoneNumber", 10);

                // Save the modified PDF directly via the editor
                editor.Save(outputPath);
            }
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
