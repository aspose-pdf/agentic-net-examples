// Read PDF Form Field Value and Save to Text File
//
// Shows how to bind a PDF form with Aspose.Pdf.Facades.Form, retrieve the current value of a
// specific field (Question1), and write that value to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormA.pdf";
        const string outputPath = "Question1Current.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            using (Form form = new Form())
            {
                // Bind the PDF form
                form.BindPdf(pdfPath);

                // Retrieve the current value of the field named "Question1"
                // Use Form.GetField (the correct API) instead of the non‑existent GetFieldValue
                string currentValue = form.GetField("Question1");

                // Save the value to a text file
                File.WriteAllText(outputPath, currentValue ?? string.Empty);
            }

            Console.WriteLine($"Current value of 'Question1' saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
