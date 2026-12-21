// Replace XML Placeholders and Bind to PDF
//
// Shows how to load an XML template, replace runtime placeholder tokens, bind the updated XML to an
// XFA PDF form using Aspose.Pdf, and save the resulting PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfTemplatePath = "template.pdf";
        const string xmlTemplatePath = "data.xml";
        const string outputPdfPath   = "output.pdf";

        if (!File.Exists(pdfTemplatePath) || !File.Exists(xmlTemplatePath))
        {
            Console.Error.WriteLine("Required input files are missing.");
            return;
        }

        // Load the XML template
        XDocument xmlDoc = XDocument.Load(xmlTemplatePath);

        // Runtime values to replace placeholders
        string userName = Environment.UserName;
        string currentDate = DateTime.Now.ToString("yyyy-MM-dd");

        // Replace placeholder tokens (e.g., {{UserName}}, {{Date}}) in all text nodes
        foreach (var element in xmlDoc.Descendants())
        {
            if (!element.HasElements && !string.IsNullOrEmpty(element.Value))
            {
                string updated = element.Value
                    .Replace("{{UserName}}", userName)
                    .Replace("{{Date}}", currentDate);
                element.Value = updated;
            }
        }

        // Save the modified XML to a temporary file
        string tempXmlPath = Path.GetTempFileName();
        xmlDoc.Save(tempXmlPath);

        // Load the PDF template and bind the updated XML data
        using (Document pdfDoc = new Document(pdfTemplatePath))
        {
            // Bind XML to the PDF (used for XFA forms)
            pdfDoc.BindXml(tempXmlPath);

            // Save the resulting PDF
            pdfDoc.Save(outputPdfPath);
        }

        // Clean up the temporary XML file
        File.Delete(tempXmlPath);

        Console.WriteLine($"PDF generated successfully: {outputPdfPath}");
    }
}