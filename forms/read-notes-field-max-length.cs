using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string notesLimitPath = "notes_limit.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Find the form field named "notes"
            TextBoxField? notesField = null;
            foreach (Field field in doc.Form)
            {
                if (field is TextBoxField txt &&
                    string.Equals(txt.PartialName, "notes", StringComparison.OrdinalIgnoreCase))
                {
                    notesField = txt;
                    break;
                }
            }

            if (notesField == null)
            {
                Console.Error.WriteLine("Notes field not found in the PDF.");
            }
            else
            {
                // MaxLen property gives the maximum number of characters allowed
                int maxLen = notesField.MaxLen;

                // Write the limit to a text file
                File.WriteAllText(notesLimitPath, maxLen.ToString());
                Console.WriteLine($"Notes field max length ({maxLen}) written to {notesLimitPath}");
            }

            // Save the (potentially unchanged) document
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved to {outputPdfPath}");
    }
}