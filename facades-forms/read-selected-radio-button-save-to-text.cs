// Read Selected Radio Button from PDF Form and Save to Text
//
// Demonstrates how to bind a PDF containing an AcroForm, retrieve the current selection of a
// radio‑button group, and write the value to a text file using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "OptionsForm.pdf";
        const string outputPath = "SizeSelected.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Form is a Facades class used to work with AcroForm fields.
            using (Form form = new Form())
            {
                // Load the PDF that contains the form.
                form.BindPdf(pdfPath);

                // Retrieve the current selection of the radio‑button group named "SizeButton".
                // For radio‑button groups Form.GetField returns the export value of the selected button.
                string selectedSize = form.GetField("SizeButton");

                // If the field is not found or no option is selected, GetField returns null.
                selectedSize ??= string.Empty;

                // Write the selected value to a text file.
                File.WriteAllText(outputPath, selectedSize);
            }

            Console.WriteLine($"Selected size saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
