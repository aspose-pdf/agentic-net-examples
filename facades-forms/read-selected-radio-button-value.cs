// Read Selected Radio Button Value from PDF and Save to Text
//
// Demonstrates how to bind a PDF containing a radio button, retrieve the currently selected option
// for the "GenderButton" field, and write that value to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

// Alias the Facade Form class to avoid ambiguity with Aspose.Pdf.Forms.Form
using FacadeForm = Aspose.Pdf.Facades.Form;

class Program
{
    static void Main()
    {
        const string pdfPath = "RadioForm.pdf";
        const string outputPath = "SelectedGender.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // The Facade Form implements IDisposable, so we can use a using‑statement.
            using (FacadeForm form = new FacadeForm())
            {
                // Bind the existing PDF that contains the radio button field.
                form.BindPdf(pdfPath);

                // GetField returns the current value of the field as a string.
                // No need to cast to RadioButtonField – the Facade API does not expose the field object.
                string selectedGender = form.GetField("GenderButton") ?? string.Empty;

                // Save the selected value to a text file.
                File.WriteAllText(outputPath, selectedGender);
                Console.WriteLine($"Selected gender '{selectedGender}' saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
