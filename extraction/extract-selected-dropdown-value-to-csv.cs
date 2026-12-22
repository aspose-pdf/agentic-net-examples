// Extract Selected DropDown Value to CSV
//
// Opens a PDF, reads the selected option of a ComboBox (drop‑down) field named "dropdown1", and
// writes that value to a CSV file with a header.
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
        // Path to the source PDF containing the DropDown field
        const string pdfPath = "input.pdf";

        // Path to the CSV file where the selected option will be written
        const string csvPath = "selected_option.csv";

        // Ensure the PDF file exists before proceeding
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Retrieve the ComboBox (drop‑down) field named "dropdown1"
            // The Form collection returns a generic Field; cast it to ComboBoxField
            ComboBoxField dropdown = doc.Form["dropdown1"] as ComboBoxField;

            if (dropdown == null)
            {
                Console.Error.WriteLine("DropDown field 'dropdown1' not found.");
                return;
            }

            // Get the selected value; if nothing is selected, use an empty string
            string selectedValue = dropdown.Value ?? string.Empty;

            // Write the selected value to a CSV file
            // First line is a header, second line contains the value (quoted to handle commas)
            using (StreamWriter writer = new StreamWriter(csvPath, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine("SelectedOption");
                writer.WriteLine($"\"{selectedValue}\"");
            }

            Console.WriteLine($"Selected option written to '{csvPath}'.");
        }
    }
}
