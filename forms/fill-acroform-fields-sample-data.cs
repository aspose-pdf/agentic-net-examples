// Fill AcroForm Fields in PDF with Sample Data
//
// Demonstrates loading a PDF that contains AcroForm fields, populating each field with example
// values based on its type, and saving the result as a new PDF.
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
        const string inputPath = "input.pdf";
        const string outputPath = "filled.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF containing AcroForm fields
        using (Document doc = new Document(inputPath))
        {
            // Iterate over each form field and assign sample data
            foreach (var field in doc.Form.Fields)
            {
                switch (field)
                {
                    case TextBoxField textBox:
                        textBox.Value = "Sample Text";
                        break;

                    case CheckboxField checkBox:
                        checkBox.Checked = true;
                        break;

                    case RadioButtonField radioGroup:
                        // Select the first available option (options are 1‑based)
                        if (radioGroup.Options.Count > 0)
                        {
                            // Options[1] is the first option; its Index is also 1‑based
                            radioGroup.Selected = radioGroup.Options[1].Index;
                        }
                        break;

                    case ListBoxField listBox:
                        // Select the first item (indices are 1‑based)
                        if (listBox.Options.Count > 0)
                        {
                            listBox.SelectedItems = new[] { 1 };
                        }
                        break;

                    case ComboBoxField comboBox:
                        // Select the first option (indices are 1‑based)
                        if (comboBox.Options.Count > 0)
                        {
                            comboBox.Selected = comboBox.Options[1].Index;
                        }
                        break;

                    default:
                        // Fallback for any other field types
                        field.Value = "Sample Data";
                        break;
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Filled PDF saved to '{outputPath}'.");
    }
}
