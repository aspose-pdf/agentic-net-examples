using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string fieldName  = "datePicker"; // name of the DatePicker form field to delete

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Delete the specified form field (DatePicker) from the document's form collection
            doc.Form.Delete(fieldName);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"DatePicker field '{fieldName}' removed. Updated PDF saved to '{outputPath}'.");
    }
}