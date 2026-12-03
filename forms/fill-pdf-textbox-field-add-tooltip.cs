using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "FormTemplate.pdf";
        const string outputPath = "ReportFormFilled.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Locate the textbox field named "Title"
            if (doc.Form != null && doc.Form["Title"] is TextBoxField titleField)
            {
                // Set the field's displayed value
                titleField.Value = "Annual Report";

                // Add a tooltip via the AlternateName property
                titleField.AlternateName = "Annual Report";
            }
            else
            {
                Console.Error.WriteLine("TextBoxField 'Title' not found.");
            }

            // Save the filled form
            doc.Save(outputPath);
        }

        Console.WriteLine($"Form saved to '{outputPath}'.");
    }
}