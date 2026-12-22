// Extract PDF Page Size and SubmitFormAction Presence to CSV
//
// The example opens a PDF, reads each page's width and height, checks if any form field on the page
// has a SubmitFormAction, and writes this information to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "pages_info.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Prepare a map for each page indicating whether a SubmitFormAction exists
            var submitActionPerPage = new Dictionary<int, bool>();
            for (int i = 1; i <= doc.Pages.Count; i++)
                submitActionPerPage[i] = false;

            // Iterate over all form fields and check their actions for SubmitFormAction
            if (doc.Form != null && doc.Form.Fields != null)
            {
                foreach (Field field in doc.Form.Fields)
                {
                    // The field's page is given by PageIndex (0‑based). Convert to 1‑based.
                    int pageNumber = field.PageIndex + 1;

                    // Helper: does this field have any SubmitFormAction attached?
                    bool hasSubmit = IsSubmitFormActionPresent(field.Actions);
                    if (hasSubmit && submitActionPerPage.ContainsKey(pageNumber))
                        submitActionPerPage[pageNumber] = true;
                }
            }

            // Write CSV header and page data
            using (StreamWriter writer = new StreamWriter(outputCsvPath))
            {
                writer.WriteLine("PageNumber,Width,Height,HasSubmitFormAction");
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];
                    double width = page.PageInfo.Width;
                    double height = page.PageInfo.Height;
                    bool hasSubmit = submitActionPerPage[i];
                    writer.WriteLine($"{i},{width},{height},{hasSubmit}");
                }
            }

            Console.WriteLine($"CSV file created at '{outputCsvPath}'.");
        }
    }

    // Checks all possible action slots of a field for a SubmitFormAction instance.
    private static bool IsSubmitFormActionPresent(AnnotationActionCollection actions)
    {
        if (actions == null)
            return false;

        return actions.OnEnter is SubmitFormAction ||
               actions.OnExit is SubmitFormAction ||
               actions.OnPressMouseBtn is SubmitFormAction ||
               actions.OnReleaseMouseBtn is SubmitFormAction ||
               actions.OnReceiveFocus is SubmitFormAction ||
               actions.OnLostFocus is SubmitFormAction ||
               actions.OnOpenPage is SubmitFormAction ||
               actions.OnClosePage is SubmitFormAction ||
               actions.OnShowPage is SubmitFormAction ||
               actions.OnHidePage is SubmitFormAction ||
               actions.OnModifyCharacter is SubmitFormAction ||
               actions.OnValidate is SubmitFormAction ||
               actions.OnFormat is SubmitFormAction ||
               actions.OnCalculate is SubmitFormAction;
    }
}
