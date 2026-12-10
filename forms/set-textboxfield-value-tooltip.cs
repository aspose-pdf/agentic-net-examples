using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath  = "EmployeeForm.pdf";
        const string outputPath = "EmployeeUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the TextBoxField named "EmployeeID"
            if (doc.Form["EmployeeID"] is TextBoxField employeeIdField)
            {
                // Set the field value
                employeeIdField.Value = "E12345";

                // Add a tooltip (displayed when the user hovers over the field)
                // Tooltip is stored in the AlternateName property for form fields
                employeeIdField.AlternateName = "ID number";
            }
            else
            {
                Console.Error.WriteLine("TextBoxField 'EmployeeID' not found.");
            }

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
