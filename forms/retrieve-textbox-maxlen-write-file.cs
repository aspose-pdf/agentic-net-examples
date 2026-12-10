// Retrieve TextBox Max Length and Write to File
//
// Shows how to load a PDF with Aspose.Pdf, get the MaxLen property of a TextBox form field named
// "securityQuestion", save that limit to a text file, and then save the PDF.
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
        const string outputPath = "output.pdf";
        const string txtPath = "security_limit.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Retrieve the form field named "securityQuestion"
            var field = doc.Form["securityQuestion"] as TextBoxField;
            if (field == null)
            {
                Console.Error.WriteLine("Form field 'securityQuestion' not found or not a TextBoxField.");
            }
            else
            {
                // MaxLen gives the maximum allowed characters
                int maxLen = field.MaxLen;

                // Store the limit in a text file
                File.WriteAllText(txtPath, maxLen.ToString());
            }

            // Save the (potentially modified) PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Security limit written to {txtPath}");
    }
}
