// Extract Button Field Values from PDF Form
//
// Demonstrates how to load a PDF, iterate through its form fields, retrieve the values of button-
// type fields, and write those values to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // Form, ButtonField, etc.

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "button_values.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document. The Document implements IDisposable, so we use a using block.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Access the form object (Aspose.Pdf.Forms.Form)
            Form form = pdfDoc.Form;

            List<string> outputLines = new List<string>();

            if (form != null && form.Fields != null)
            {
                // Iterate over all fields in the form
                foreach (var field in form.Fields)
                {
                    // We are interested only in button fields (push buttons, radio buttons, check boxes)
                    if (field is ButtonField)
                    {
                        // Field name (fallback to FullName if Name is null)
                        string fieldName = field.Name ?? field.FullName ?? "(unnamed)";

                        // The current value of the button (selected option, if any)
                        string fieldValue = field.Value?.ToString() ?? string.Empty;

                        outputLines.Add($"{fieldName}: {fieldValue}");
                    }
                }
            }

            // Write the collected button values to the text file
            try
            {
                File.WriteAllLines(outputTxtPath, outputLines);
                Console.WriteLine($"Button values saved to '{outputTxtPath}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}
