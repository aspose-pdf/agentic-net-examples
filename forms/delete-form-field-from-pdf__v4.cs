using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string fieldName = "profilePicture";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, delete the specified form field, and save the result
        using (Document doc = new Document(inputPath))
        {
            // Ensure the form and the field exist before attempting deletion
            if (doc.Form != null && doc.Form[fieldName] != null)
            {
                doc.Form.Delete(fieldName);
            }

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Form field '{fieldName}' removed. Saved to '{outputPath}'.");
    }
}