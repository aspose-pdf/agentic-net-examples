// Extract List Box Options from PDF Form and Save to Text File
//
// Loads a PDF form, exports its fields to JSON, finds the field named "Question1", extracts its
// selectable options, and writes each option to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using Aspose.Pdf; // Document and Forms API

class Program
{
    static void Main()
    {
        const string pdfPath = "FormA.pdf";
        const string outputTxt = "Question1Options.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(pdfPath))
        {
            // Export form fields to JSON using the Document's Form object (not the facade)
            using (MemoryStream jsonStream = new MemoryStream())
            {
                doc.Form.ExportToJson(jsonStream);
                jsonStream.Position = 0;

                // Read the JSON text
                string json;
                using (StreamReader reader = new StreamReader(jsonStream))
                {
                    json = reader.ReadToEnd();
                }

                // Parse JSON to locate the field named "Question1"
                JsonNode rootNode = JsonNode.Parse(json);
                JsonArray fieldsArray = rootNode?["Fields"]?.AsArray();

                if (fieldsArray == null)
                {
                    Console.Error.WriteLine("No form fields found in the PDF.");
                    return;
                }

                foreach (JsonNode fieldNode in fieldsArray)
                {
                    string fieldName = fieldNode?["FullName"]?.GetValue<string>();
                    if (fieldName == "Question1")
                    {
                        // Options are stored in the "Options" array for list/combo boxes
                        JsonArray optionsArray = fieldNode?["Options"]?.AsArray();

                        if (optionsArray == null)
                        {
                            Console.WriteLine("Question1 has no selectable options.");
                            return;
                        }

                        // Write each option to the output text file
                        using (StreamWriter writer = new StreamWriter(outputTxt, false))
                        {
                            foreach (JsonNode optionNode in optionsArray)
                            {
                                string option = optionNode?.GetValue<string>() ?? string.Empty;
                                writer.WriteLine(option);
                            }
                        }

                        Console.WriteLine($"Options for Question1 written to '{outputTxt}'.");
                        return;
                    }
                }

                Console.WriteLine("Field 'Question1' not found in the PDF form.");
            }
        }
    }
}
